using System.Collections;
using UnityEngine;

// 손님 자리 하나(CustomerSpot_L/R)에 붙인다. 등장·주문·기다림·결제·떠남을 이 자리에서 처리한다(설계서 p14~16).
// 손님은 걷지 않고 이 자리에서 나타났다 사라진다. 소리는 손님 자리에서 난다(p28, Spatial Blend 1).
// 같은 프레임에 봉투가 차고 장사 120초가 끝나면 결제가 먼저(DEV_PLAN F2-14). Shop(순서 0)의 LateUpdate보다 먼저 돈다.
[DefaultExecutionOrder(-10)]
public class Customer : MonoBehaviour
{
    public bool isLeft;       // 두 자리에 동시에 오면 왼쪽 먼저 주문을 받는다
    public Transform model;   // 손님 모습. 자리의 자식
    public Transform bagSpot; // 이 손님의 봉투 자리(Spot_Bag_L/R)
    public BagBox bag;
    public Transform bagModel; // 매대 위 봉투 모양(PaperBag_L/R). 결제 뒤 손님에게 건너간다
    public OrderBubble bubble; // 머리 위 말풍선
    public float arriveDelay = 3f;  // 자리가 빈 뒤 다음 손님까지(장사 시작 때도 3초 뒤)
    public float popSeconds = 0.3f; // 크기 0→1
    public float waitSeconds = 30f;
    public float hurryAt = 15f;     // 남은 15초: 노란 링·땀방울
    public float urgentAt = 7f;     // 남은 7초: 빨간 링·느낌표·"빨리요!"·발 구르는 소리
    public AudioClip[] arriveVoices; // 손님 목소리. 무작위 없이 차례로
    public AudioClip footTapping;    // 반복
    public AudioClip[] poutVoices;   // 토라지는 소리. 차례로
    public AudioClip coin;           // 결제 동전 소리(덜 익음이 섞였을 때)
    public AudioClip bigCoin;        // 모두 완벽: 큰 동전 소리
    public AudioClip cheer;          // 모두 완벽: 환호
    public Color happyColor = new Color(0.9f, 0.3f, 0.45f);
    public Color sadColor = new Color(0.2f, 0.25f, 0.45f);
    public float rawRate = 0.4f;     // 덜 익음 값 = 0.4P
    public float payShowSeconds = 1f; // "+금액"을 보여 준 뒤 떠남
    public float bagSeconds = 0.5f;   // 봉투가 손님 쪽으로 건너가는 시간
    public float bagHandHeight = 1f;  // 손님 발에서 봉투를 받는 높이(m). 매대(1.0m) 위로 건너가게
    public float bagHandForward = 0.2f; // 손님 앞(매대 쪽)으로 내민 손. 몸에 가려지지 않게
    public float leaveSeconds = 1f;  // 뒤로 1m 미끄러지며 사라짐
    public float leaveDistance = 1f;
    public Color angryColor = new Color(0.85f, 0.15f, 0.1f);

    public bool IsPresent { get; private set; } // 떠나는 동안에도 true(자리는 사라진 뒤에 빈다)
    public bool IsLeaving { get; private set; }
    public int Order { get; private set; } // 붕어빵 몇 마리
    public bool IsPractice { get; private set; } // 연습 손님: 재촉 없음
    public bool Paid { get; private set; }
    public float WaitLeft { get; private set; }
    public bool ReadyToArrive => !IsPresent && emptyFor >= arriveDelay;

    Vector3 modelScale;
    Vector3 modelPosition;
    Transform bagParent;
    Vector3 bagPosition;
    Quaternion bagRotation;
    Vector3 bagScale;
    float emptyFor;
    float popFor;
    int urgency;
    bool paused;
    int arrivals;
    int pouts;
    AudioSource voice;
    AudioSource tapping;

    void Awake()
    {
        modelScale = model.localScale;
        modelPosition = model.localPosition;
        bagParent = bagModel.parent;
        bagPosition = bagModel.localPosition;
        bagRotation = bagModel.localRotation;
        bagScale = bagModel.localScale;
        voice = MakeSource(false);
        tapping = MakeSource(true);
        tapping.clip = footTapping;
        Hide();
    }

    void Update()
    {
        if (!IsOpen) return;

        // 기다림이 끝나면 SalesManager가 주문과 함께 Arrive를 부른다
        // 지은 이벤트 중에는 다음 손님 3초와 기다림 30초가 멈춘다(담기·결제는 됨)
        if (!IsPresent)
        {
            if (!Shop.EventActive) emptyFor += Time.deltaTime;
            return;
        }
        if (IsLeaving) return;
        if (Shop.EventActive != paused) SetPaused(Shop.EventActive);

        if (popFor < popSeconds)
        {
            popFor += Time.deltaTime;
            model.localScale = modelScale * Mathf.Clamp01(popFor / popSeconds);
        }

        if (paused || IsPractice) return;

        WaitLeft = Mathf.Max(0f, WaitLeft - Time.deltaTime);
        bubble.SetTimeLeft(WaitLeft / waitSeconds);
        int level = WaitLeft <= urgentAt ? 2 : WaitLeft <= hurryAt ? 1 : 0;
        if (level != urgency)
        {
            urgency = level;
            bubble.SetUrgency(level);
            if (level == 2) tapping.Play();
        }

        if (WaitLeft <= 0f) TimeUp();
    }

    // 봉투가 차는 프레임에 결제한다. BagBox의 트리거(물리)는 Update보다 먼저 돈다
    // 연습(연습 손님)과 장사 중에만 손님이 돈다
    static bool IsOpen => Shop.Phase == ShopPhase.Business || Shop.Phase == ShopPhase.Tutorial;

    void LateUpdate()
    {
        if (!IsOpen) return;
        if (IsPresent && !IsLeaving && Order > 0 && bag.Count >= Order) Pay();
    }

    // 결제: 완벽 수 × P + 덜 익음 수 × 0.4P (P = Shop.PerfectPrice, 만 원)
    void Pay()
    {
        Paid = true;
        int p = Shop.PerfectPrice;
        int amount = bag.PerfectCount * p + Mathf.RoundToInt(bag.RawCount * rawRate * p);
        Shop.AddMoney(amount, bubble.transform.position);
        Shop.SoldPerfect += bag.PerfectCount;
        Shop.SoldRaw += bag.RawCount;
        bubble.ShowMoney(amount);
        // 모두 완벽이면 기뻐하고, 덜 익음(또는 탄 것)이 섞이면 시무룩(p29)
        bool happy = bag.PerfectCount == bag.Count;
        if (happy)
        {
            bubble.React(true, "와!", happyColor);
            voice.PlayOneShot(bigCoin);
            voice.PlayOneShot(cheer);
        }
        else
        {
            bubble.React(false, "덜 익었네…", sadColor);
            voice.PlayOneShot(coin);
        }
        StartCoroutine(PaidLeave());
    }

    // 결제 뒤: 봉투가 0.5초 동안 손님에게 건너가고, "+금액"·반응을 다 보여 준 뒤(1초) 봉투를 든 채 떠난다
    IEnumerator PaidLeave()
    {
        IsLeaving = true;
        tapping.Stop();
        Vector3 toStall = bagSpot.position - model.position;
        toStall.y = 0f;
        Vector3 target = model.position + Vector3.up * bagHandHeight + toStall.normalized * bagHandForward;
        float speed = Vector3.Distance(bagModel.position, target) / bagSeconds;
        while (bagModel.position != target)
        {
            bagModel.position = Vector3.MoveTowards(bagModel.position, target, speed * Time.deltaTime);
            yield return null;
        }
        bagModel.SetParent(model, true);
        if (payShowSeconds > bagSeconds) yield return new WaitForSeconds(payShowSeconds - bagSeconds);
        yield return Leave();
    }

    void SetPaused(bool on)
    {
        paused = on;
        bubble.SetPaused(on);
        if (on) tapping.Pause();
        else if (urgency == 2) tapping.UnPause();
    }

    // 장사 끝: 그 자리에 멈춘다(기다림이 줄지 않아 놓친 손님이 아님). 사라지는 것은 SalesManager가 정한다
    public void Freeze()
    {
        tapping.Stop();
    }

    // 연습 손님 60초 끝: 0원으로 조용히 떠남(놓친 손님 아님)
    public void LeaveWithoutBuying(string text)
    {
        bubble.Say(text, bubble.textColor);
        StartCoroutine(Leave());
    }

    // 장사가 시작될 때 빈 자리는 그때부터 arriveDelay를 다시 센다
    public void RestartArriveDelay()
    {
        if (!IsPresent) emptyFor = 0f;
    }

    // 30초 끝: 0원, 봉투 속 붕어빵은 버림(다음 손님 때 봉투가 비어 시작), 놓친 손님 +1, 콤보는 그대로
    void TimeUp()
    {
        Shop.Missed++;
        bubble.Say("흥!", angryColor);
        if (poutVoices.Length > 0) voice.PlayOneShot(poutVoices[pouts++ % poutVoices.Length]);
        StartCoroutine(Leave());
    }

    // 손님에서 봉투 반대쪽(거리 쪽)으로 미끄러지며 사라진다
    IEnumerator Leave()
    {
        IsLeaving = true;
        tapping.Stop();
        Vector3 away = model.position - bagSpot.position;
        away.y = 0f;
        Vector3 target = model.position + away.normalized * leaveDistance;
        float speed = leaveDistance / leaveSeconds;
        while (model.position != target)
        {
            model.position = Vector3.MoveTowards(model.position, target, speed * Time.deltaTime);
            model.localScale = modelScale * Mathf.Clamp01(Vector3.Distance(model.position, target) / leaveDistance);
            yield return null;
        }
        Hide();
    }

    public void Arrive(int order, bool practice = false)
    {
        Order = order;
        IsPractice = practice;
        Paid = false;
        IsPresent = true;
        IsLeaving = false;
        popFor = 0f;
        WaitLeft = waitSeconds;
        urgency = 0;
        paused = false;
        model.localScale = Vector3.zero;
        model.gameObject.SetActive(true);
        bag.Clear();
        bubble.Show(order);
        if (practice) bubble.Headline("사장님, " + order + "개요!");
        if (arriveVoices.Length > 0) voice.PlayOneShot(arriveVoices[arrivals++ % arriveVoices.Length]);
    }

    // 떠난 뒤 부른다. 자리가 비고 arriveDelay 뒤 다음 손님이 온다.
    public void Hide()
    {
        StopAllCoroutines();
        IsPresent = false;
        IsLeaving = false;
        emptyFor = 0f;
        model.localPosition = modelPosition;
        model.gameObject.SetActive(false);
        // 건네준 봉투는 다음 손님을 위해 매대로 돌아온다
        bagModel.SetParent(bagParent, false);
        bagModel.localPosition = bagPosition;
        bagModel.localRotation = bagRotation;
        bagModel.localScale = bagScale;
        bubble.Hide();
        bag.Clear();
        tapping.Stop();
    }

    AudioSource MakeSource(bool loop)
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.loop = loop;
        s.spatialBlend = 1f;
        return s;
    }
}
