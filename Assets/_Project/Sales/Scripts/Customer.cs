using UnityEngine;

// 손님 자리 하나(CustomerSpot_L/R)에 붙인다. 등장·주문·기다림·결제·떠남을 이 자리에서 처리한다(설계서 p14~16).
// 손님은 걷지 않고 이 자리에서 나타났다 사라진다. 소리는 손님 자리에서 난다(p28, Spatial Blend 1).
public class Customer : MonoBehaviour
{
    public bool isLeft;       // 두 자리에 동시에 오면 왼쪽 먼저 주문을 받는다
    public Transform model;   // 손님 모습. 자리의 자식
    public Transform bagSpot; // 이 손님의 봉투 자리(Spot_Bag_L/R)
    public OrderBubble bubble; // 머리 위 말풍선
    public float arriveDelay = 3f;  // 자리가 빈 뒤 다음 손님까지(장사 시작 때도 3초 뒤)
    public float popSeconds = 0.3f; // 크기 0→1
    public float waitSeconds = 30f;
    public float hurryAt = 15f;     // 남은 15초: 노란 링·땀방울
    public float urgentAt = 7f;     // 남은 7초: 빨간 링·느낌표·"빨리요!"·발 구르는 소리
    public AudioClip[] arriveVoices; // 손님 목소리. 무작위 없이 차례로
    public AudioClip footTapping;    // 반복

    public bool IsPresent { get; private set; }
    public int Order { get; private set; } // 붕어빵 몇 마리
    public float WaitLeft { get; private set; }
    public bool ReadyToArrive => !IsPresent && emptyFor >= arriveDelay;

    Vector3 modelScale;
    float emptyFor;
    float popFor;
    int urgency;
    int arrivals;
    AudioSource voice;
    AudioSource tapping;

    void Awake()
    {
        modelScale = model.localScale;
        voice = MakeSource(false);
        tapping = MakeSource(true);
        tapping.clip = footTapping;
        Hide();
    }

    void Update()
    {
        if (Shop.Phase != ShopPhase.Business) return;

        // 기다림이 끝나면 SalesManager가 주문과 함께 Arrive를 부른다
        if (!IsPresent)
        {
            emptyFor += Time.deltaTime;
            return;
        }

        if (popFor < popSeconds)
        {
            popFor += Time.deltaTime;
            model.localScale = modelScale * Mathf.Clamp01(popFor / popSeconds);
        }

        WaitLeft = Mathf.Max(0f, WaitLeft - Time.deltaTime);
        bubble.SetTimeLeft(WaitLeft / waitSeconds);
        int level = WaitLeft <= urgentAt ? 2 : WaitLeft <= hurryAt ? 1 : 0;
        if (level != urgency)
        {
            urgency = level;
            bubble.SetUrgency(level);
            if (level == 2) tapping.Play();
        }
    }

    public void Arrive(int order)
    {
        Order = order;
        IsPresent = true;
        popFor = 0f;
        WaitLeft = waitSeconds;
        urgency = 0;
        model.localScale = Vector3.zero;
        model.gameObject.SetActive(true);
        bubble.Show(order);
        if (arriveVoices.Length > 0) voice.PlayOneShot(arriveVoices[arrivals++ % arriveVoices.Length]);
    }

    // 떠난 뒤 부른다. 자리가 비고 arriveDelay 뒤 다음 손님이 온다.
    public void Hide()
    {
        IsPresent = false;
        emptyFor = 0f;
        model.gameObject.SetActive(false);
        bubble.Hide();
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
