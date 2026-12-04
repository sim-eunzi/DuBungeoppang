using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// 1구 틀 하나(한 마리)의 굽기 단계: 빈 틀 → 반죽 → 굽는 중 → 뒤집어 꺼내는 중 → 빈 틀 (설계서 p9~11, 숫자 p21~23).
// 판정은 거리·각도·타이머로만 한다. 같이 쓰는 값은 Fish.state, Mold.Combo/BurntCount/Tray, Shop.AddMoney/Phase.
[RequireComponent(typeof(Mold))]
public class MoldStation : MonoBehaviour
{
    enum Step { Empty, Batter, Baking, Out }

    [Header("물건")]
    public Kettle kettle;
    public BeanScoop scoop;
    public Dial dial;
    public XRSimpleInteractable handle;
    public Fish fishPrefab;
    public Transform traySlots;     // 자식 12개 = 쟁반 칸(Mold.Tray와 같은 순서)
    public Transform trash;

    [Header("틀 부품")]
    public Transform pourPoint;
    public Transform flipPivot;     // 로컬 Z축(손잡이 방향)으로 돈다
    public Transform lidPivot;      // 로컬 X축으로 열고 닫는다(부모 LidHinge가 경첩 방향을 정한다)
    public Transform[] cells = new Transform[1];
    public GameObject[] batter = new GameObject[1];
    public GameObject[] beans = new GameObject[1];
    public Renderer rim;
    public Renderer handleRenderer;
    public Renderer steam;
    public TextMesh label;

    [Header("붓기 (설계서 p21~22)")]
    public float pourDistance = 0.12f;
    public float batterSeconds = 0.8f;
    public float beanSeconds = 0.3f;
    public float beanHintAfter = 5f;
    public float lidSeconds = 0.3f;
    public float lidOpenAngle = -100f;

    [Header("굽기 시간 (초)")]
    public float perfectFrom = 6f;
    public float warnFrom = 8.5f;
    public float burntFrom = 10f;
    public float autoDiscardAt = 15f;
    public float tutorialHoldAt = 8f;

    [Header("뒤집기·꺼내기")]
    public float flipAngle = 75f;
    public float flipSeconds = 0.5f;
    public float judgeSeconds = 1f;
    public float moveSeconds = 0.5f;
    public float liftSeconds = 0.2f;
    public Color perfectText = new Color(0.55f, 1f, 0.45f);
    public Color rawText = new Color(0.95f, 0.88f, 0.7f);
    public Color burntText = new Color(1f, 0.35f, 0.3f);
    public Color[] comboColors = { new Color(1f, 0.9f, 0.3f), new Color(1f, 0.65f, 0.2f), new Color(1f, 0.4f, 0.45f), new Color(0.85f, 0.45f, 1f) };  // 콤보 2·3·4·5+    // 홈에서 붕어빵이 들리는 시간

    [Header("콤보 (만 원)")]
    public int comboBonus = 100;
    public int comboBonusMax = 400;

    [Header("색")]
    public Color rimGreen = new Color(0.45f, 0.72f, 0.42f);
    public Color rimRed = new Color(0.82f, 0.38f, 0.30f);
    public Color handleHeld = new Color(1f, 1f, 0.8f);
    public Color handleWarn = new Color(1f, 0.5f, 0f);

    [Header("붕어빵 겉모습 (상태별 머티리얼)")]
    public Material rawMaterial;
    public Material perfectMaterial;
    public Material burntMaterial;

    [Header("소리 (없으면 건너뜀)")]
    public AudioSource sfx;
    public AudioSource sizzle;
    public AudioClip sizzleSmall, sizzleLoud;
    public AudioClip beanClip, lidClip, dingClip, hissClip, flipClip, failClip, coinClip, trayClip, trashClip;
    public AudioClip[] perfectClips = new AudioClip[5];   // 콤보 1~5

    [Header("진동 세기 (설계서 p27)")]
    public float weak = 0.3f;
    public float mid = 0.6f;
    public float strong = 1f;

    Step step;
    float pourTime, beanTime, batterAt, bakeTime;
    float lidAngle, sayUntil;
    Color rimBase, handleBase;
    Transform hand;                     // 손잡이를 잡은 손
    XRBaseInputInteractor handHaptic;
    Quaternion grabRotation;
    bool flippedThisGrab;
    bool lidOpening;
    TextMesh labelShadow;
    Vector3 labelPos, labelScale;
    float sayAt;
    bool sayPop;                    // 꺼낼 때 뚜껑을 연다
    XRBaseInputInteractor[] hands;
    Vector3[] batterScale;

    public float BakeTime => bakeTime;
    public bool WantsBeanHint => step == Step.Batter && Time.time - batterAt >= beanHintAfter;

    void Awake()
    {
        rimBase = rim.material.color;
        handleBase = handleRenderer.material.color;
        lidAngle = lidOpenAngle;
        batterScale = System.Array.ConvertAll(batter, b => b.transform.localScale);
        handle.selectEntered.AddListener(a => BeginGrab(a.interactorObject.transform));
        handle.selectExited.AddListener(_ => EndGrab());
        label.text = "";
        labelPos = label.transform.localPosition;
        labelScale = label.transform.localScale;
        labelShadow = Instantiate(label, label.transform);  // 글자 바로 뒤 그림자
        labelShadow.name = "Shadow";
        labelShadow.transform.localPosition = new Vector3(0.0018f, -0.0018f, 0.001f);  // 오른쪽 아래, 살짝 뒤
        labelShadow.transform.localRotation = Quaternion.identity;
        labelShadow.transform.localScale = Vector3.one;
        ShowFilling(false, false);
    }

    void Start()
    {
        hands = FindObjectsByType<XRBaseInputInteractor>(FindObjectsSortMode.None);
    }

    // 손잡이를 잡은 순간의 손 회전을 기억한다. 한 번 잡을 때 한 번만 뒤집는다.
    public void BeginGrab(Transform grabbingHand)
    {
        hand = grabbingHand;
        handHaptic = hand.GetComponentInParent<XRBaseInputInteractor>();
        grabRotation = hand.rotation;
        flippedThisGrab = false;
    }

    public void EndGrab()
    {
        hand = null;
        if (step != Step.Out) flipPivot.localRotation = Quaternion.identity;
    }

    void Update()
    {
        ShowLabel();
        ShowLid();
        ShowHandle();

        // 굽기는 연습·장사 때만 흐른다. Result가 되면 그 프레임부터 멈춘다.
        if (Shop.Phase != ShopPhase.Tutorial && Shop.Phase != ShopPhase.Business) return;

        if (step == Step.Empty) Pour();
        else if (step == Step.Batter) AddBeans();
        else if (step == Step.Baking) Bake();
    }

    void Pour()
    {
        if (!kettle.IsTilted || Vector3.Distance(kettle.spout.position, pourPoint.position) > pourDistance) return;
        pourTime += Time.deltaTime;
        SpreadBatter(pourTime / batterSeconds);
        if (pourTime < batterSeconds) return;

        step = Step.Batter;
        batterAt = Time.time;
        beanTime = 0f;
        ShowFilling(true, false);
        Buzz(kettle.Grab.firstInteractorSelecting as XRBaseInputInteractor, weak, 0.1f);
    }

    void AddBeans()
    {
        if (Vector3.Distance(scoop.tip.position, pourPoint.position) > pourDistance) return;
        beanTime += Time.deltaTime;
        if (beanTime < beanSeconds) return;

        // 팥이 들어간 프레임이 굽기 0초
        step = Step.Baking;
        bakeTime = 0f;
        ShowFilling(true, true);
        Play(beanClip);
        Play(lidClip);
        Loop(sizzleSmall);
        Buzz(scoop.Grab.firstInteractorSelecting as XRBaseInputInteractor, weak, 0.1f);
    }

    void Bake()
    {
        float before = bakeTime;
        bakeTime += Time.deltaTime;
        // 연습 손님 동안은 초록 가운데(8초)에서 기다린다. 장사가 되면 거기서 다시 흐른다.
        if (Shop.Phase == ShopPhase.Tutorial) bakeTime = Mathf.Min(bakeTime, tutorialHoldAt);

        if (before < perfectFrom && bakeTime >= perfectFrom)
        {
            Play(dingClip);
            foreach (var h in hands) Buzz(h, weak, 0.1f);
        }
        if (before < warnFrom && bakeTime >= warnFrom) Loop(sizzleLoud);
        if (before < burntFrom && bakeTime >= burntFrom) Play(hissClip);

        dial.Show(bakeTime);
        rim.material.color = bakeTime < perfectFrom ? rimBase : bakeTime < burntFrom ? rimGreen : rimRed;
        steam.gameObject.SetActive(true);
        steam.transform.localScale = Vector3.one * (bakeTime < perfectFrom ? 0.5f : 1f);  // 김 파티클: 익을수록 커진다
        steam.material.color = bakeTime < burntFrom ? Color.white : Color.black;

        if (bakeTime >= autoDiscardAt)
        {
            StartCoroutine(FlipOut(BakeState.Burnt, null));
            return;
        }

        if (hand == null || flippedThisGrab) return;
        float angle = Quaternion.Angle(grabRotation, hand.rotation);
        flipPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Min(angle, flipAngle));
        if (angle < flipAngle) return;

        // 연습 판은 늘 완벽: 초록 전에는 돌려도 안 뒤집힌다.
        if (Shop.Phase == ShopPhase.Tutorial && bakeTime < perfectFrom)
        {
            if (Mathf.Repeat(Time.time, 0.5f) < 0.3f) Say("초록이 되면 돌려요", 0.05f);
            return;
        }

        flippedThisGrab = true;
        var result = bakeTime < perfectFrom ? BakeState.Raw : bakeTime < burntFrom ? BakeState.Perfect : BakeState.Burnt;
        StartCoroutine(FlipOut(result, handHaptic));
    }

    // 뒤집는 순간 상태를 정한다. 1초 뒤 틀을 바로 놓고 뚜껑을 열어 홈에서 꺼내 쟁반(탐·쟁반 꽉 참은 쓰레기통)으로 보낸다.
    IEnumerator FlipOut(BakeState result, XRBaseInputInteractor flipper)
    {
        step = Step.Out;
        sizzle.Stop();
        steam.gameObject.SetActive(false);
        rim.material.color = rimBase;
        Play(flipClip);

        string text;
        Color textColor;
        if (result == BakeState.Perfect)
        {
            Mold.Combo++;
            text = "완벽!";
            textColor = perfectText;
            Play(perfectClips[Mathf.Min(Mold.Combo, perfectClips.Length) - 1]);
            int bonus = Mathf.Min(comboBonus * (Mold.Combo - 1), comboBonusMax);
            if (bonus > 0)
            {
                Shop.AddMoney(bonus, transform.position);
                Play(coinClip);
                textColor = comboColors[Mathf.Min(Mold.Combo, comboColors.Length + 1) - 2];
                text = $"콤보 {Mold.Combo}!\n<size=44><color=#FF6F00>+{bonus}만</color></size>";  // 금색 #FFB000을 리니어로
            }
            Buzz(flipper, strong, 0.15f);
        }
        else
        {
            Mold.Combo = 0;
            if (result == BakeState.Raw)
            {
                text = "덜 익음";
                textColor = rawText;
                Buzz(flipper, mid, 0.1f);
            }
            else
            {
                text = "탐 X";
                textColor = burntText;
                Mold.BurntCount += cells.Length;
                Play(failClip);
                StartCoroutine(BuzzTwice(flipper));
            }
        }
        Say(text, judgeSeconds, textColor, true);

        // 뒤집기: 틀이 반 바퀴 돈다
        Quaternion from = flipPivot.localRotation, flipped = Quaternion.Euler(0f, 0f, 180f);
        for (float t = 0f; t < flipSeconds; t += Time.deltaTime)
        {
            flipPivot.localRotation = Quaternion.Slerp(from, flipped, t / flipSeconds);
            yield return null;
        }
        flipPivot.localRotation = flipped;
        yield return new WaitForSeconds(Mathf.Max(0f, judgeSeconds - flipSeconds));

        // 다시 바로 놓고 뚜껑을 연 뒤, 홈 안의 반죽이 붕어빵이 되어 위로 들린다
        for (float t = 0f; t < flipSeconds; t += Time.deltaTime)
        {
            flipPivot.localRotation = Quaternion.Slerp(flipped, Quaternion.identity, t / flipSeconds);
            yield return null;
        }
        flipPivot.localRotation = Quaternion.identity;
        lidOpening = true;
        yield return new WaitForSeconds(lidSeconds);

        ShowFilling(false, false);
        var fish = new Fish[cells.Length];
        for (int i = 0; i < cells.Length; i++)
        {
            fish[i] = Instantiate(fishPrefab, cells[i].position, transform.rotation * Quaternion.Euler(0f, 90f, 0f), transform.parent);  // 홈 방향(머리가 안쪽)
            fish[i].state = result;
            fish[i].GetComponentInChildren<Renderer>().sharedMaterial =
                result == BakeState.Raw ? rawMaterial : result == BakeState.Perfect ? perfectMaterial : burntMaterial;
            fish[i].GetComponent<XRGrabInteractable>().enabled = false;  // 쟁반에 닿기 전에는 못 잡는다
        }
        for (float t = 0f; t < liftSeconds; t += Time.deltaTime)
        {
            for (int i = 0; i < fish.Length; i++)
                fish[i].transform.position = cells[i].position + Vector3.up * (0.08f * t / liftSeconds);
            yield return null;
        }

        // 갈 곳: 빈 칸은 Mold.Tray[i]가 null인지로 센다. 칸은 떠나는 순간 잡아 둔다(여러 틀이 같은 칸을 고르지 않게).
        var target = new Transform[fish.Length];
        bool full = false;
        for (int i = 0; i < fish.Length; i++)
        {
            int slot = result == BakeState.Burnt ? -1 : System.Array.FindIndex(Mold.Tray, f => f == null);
            if (slot < 0)
            {
                target[i] = trash;
                full |= result != BakeState.Burnt;
            }
            else
            {
                Mold.Tray[slot] = fish[i];
                target[i] = traySlots.GetChild(slot);
            }
        }
        if (full) Say("쟁반이 꽉 찼어요", 1f);

        var start = new Vector3[fish.Length];
        var startRot = new Quaternion[fish.Length];
        for (int i = 0; i < fish.Length; i++) { start[i] = fish[i].transform.position; startRot[i] = fish[i].transform.rotation; }
        for (float t = 0f; t < moveSeconds; t += Time.deltaTime)
        {
            for (int i = 0; i < fish.Length; i++)
                fish[i].transform.SetPositionAndRotation(Vector3.Lerp(start[i], target[i].position, t / moveSeconds), Quaternion.Slerp(startRot[i], target[i].rotation, t / moveSeconds));
            yield return null;
        }

        bool toTrash = false;
        for (int i = 0; i < fish.Length; i++)
        {
            if (target[i] == trash)
            {
                toTrash = true;
                Destroy(fish[i].gameObject);
                continue;
            }
            fish[i].transform.SetPositionAndRotation(target[i].position, target[i].rotation);
            fish[i].GetComponent<ReturnHome>().home = target[i];
            fish[i].GetComponent<XRGrabInteractable>().enabled = true;
        }
        Play(toTrash ? trashClip : trayClip);

        // 꺼내기가 끝나야 빈 틀
        lidOpening = false;
        dial.Show(0f);
        pourTime = 0f;
        step = Step.Empty;
    }

    // 붓는 동안 반죽이 가운데에서 홈 끝까지 퍼진다(30% → 100%)
    void SpreadBatter(float fill)
    {
        float s = Mathf.Lerp(0.3f, 1f, Mathf.Clamp01(fill));
        for (int i = 0; i < batter.Length; i++)
        {
            batter[i].SetActive(true);
            batter[i].transform.localScale = Vector3.Scale(batterScale[i], new Vector3(s, 1f, s));
        }
    }

    void ShowFilling(bool hasBatter, bool hasBeans)
    {
        foreach (var b in batter) b.SetActive(hasBatter);
        foreach (var b in beans) b.SetActive(hasBeans);
        if (!hasBatter) steam.gameObject.SetActive(false);
    }

    void ShowLid()
    {
        float target = step == Step.Baking || (step == Step.Out && !lidOpening) ? 0f : lidOpenAngle;
        lidAngle = Mathf.MoveTowards(lidAngle, target, Mathf.Abs(lidOpenAngle) / lidSeconds * Time.deltaTime);
        lidPivot.localRotation = Quaternion.Euler(lidAngle, 0f, 0f);
    }

    void ShowHandle()
    {
        bool warn = step == Step.Baking && bakeTime >= warnFrom && Mathf.Repeat(Time.time, 0.4f) < 0.2f;
        handleRenderer.material.color = warn ? handleWarn : hand != null ? handleHeld : handleBase;
    }

    void Say(string text, float seconds) => Say(text, seconds, Color.white, false);

    // 판정 글자: 톡 커졌다가(pop) 위로 뜨며 사라진다. 그림자는 같은 글자를 뒤에 어둡게 하나 더 그린다.
    void Say(string text, float seconds, Color color, bool pop)
    {
        label.text = text;
        labelShadow.text = System.Text.RegularExpressions.Regex.Replace(text, "</?color[^>]*>", "");  // 그림자는 한 색
        label.color = color.linear;  // 글자 셰이더가 감마 보정을 안 해서 미리 리니어로 바꾼다(안 하면 색이 바래 보임)
        sayAt = Time.time;
        sayUntil = sayAt + seconds;
        sayPop = pop;
    }

    void ShowLabel()
    {
        if (Time.time >= sayUntil) label.text = labelShadow.text = "";
        float t = Time.time - sayAt, k = Mathf.Clamp01(t / Mathf.Max(0.01f, sayUntil - sayAt));
        float scale = !sayPop ? 1f : t < 0.12f ? Mathf.Lerp(0.4f, 1.3f, t / 0.12f) : t < 0.25f ? Mathf.Lerp(1.3f, 1f, (t - 0.12f) / 0.13f) : 1f;
        label.transform.localScale = labelScale * scale;
        label.transform.localPosition = labelPos + Vector3.up * (sayPop ? 0.03f * k : 0f);
        float alpha = sayPop ? Mathf.Clamp01((1f - k) / 0.3f) : 1f;
        var c = label.color; c.a = alpha; label.color = c;
        labelShadow.color = new Color(0.15f, 0.08f, 0.05f, 0.8f * alpha);
    }

    void Play(AudioClip clip)
    {
        if (clip != null) sfx.PlayOneShot(clip);
    }

    void Loop(AudioClip clip)
    {
        if (clip == null) return;
        sizzle.clip = clip;
        sizzle.loop = true;
        sizzle.Play();
    }

    static void Buzz(XRBaseInputInteractor target, float amplitude, float seconds)
    {
        if (target != null) target.SendHapticImpulse(amplitude, seconds);
    }

    // "짧게 2번": 0.1초 울리고 0.1초 쉬고 한 번 더
    IEnumerator BuzzTwice(XRBaseInputInteractor target)
    {
        Buzz(target, mid, 0.1f);
        yield return new WaitForSeconds(0.2f);
        Buzz(target, mid, 0.1f);
    }
}
