using System;
using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// 지은 지나가기(F3)와 전화(F4). 설계서 p17~20, 숫자 p25~26.
// 같이 쓰는 값은 Shop.EventActive를 쓰고, 들키면 Shop.Caught(이유)만 부른다.
// 지은·길·메뉴판·폰·탁상 벨·글자판은 씬 물건을 이름으로 찾는다(비워 둔 칸만).
public class Jieun : MonoBehaviour
{
    [Header("씬 물건 (비우면 이름으로 찾음)")]
    public XROrigin xrOrigin;
    public Transform jieun;             // "Jieun_Base"
    public Transform pathStart;         // "JieunPath_Start" 왼쪽 끝
    public Transform pathEnd;           // "JieunPath_End" 오른쪽 끝
    public Transform menuBoard;         // "MenuBoard"
    public Transform textBoard;         // "TextBoard" 앞 가림판 안쪽 글자판
    public Transform phone;             // "Phone_Stall" 왼쪽 거치대 폰
    public Transform deskBell;          // "DeskBell_Tripo"
    public HapticImpulsePlayer leftHand, rightHand;

    [Header("시각표 (장사 시작부터 초)")]
    public float businessSeconds = 120f;
    public float pass1At = 30f, pass1Warn = 5f;
    public float pass2At = 92f, pass2Warn = 3f;
    public float lookSeconds = 3f;
    public float leaveSeconds = 3f;

    [Header("지나가기")]
    [Tooltip("경고 동안 걷는 거리(m). 속도 = 이 거리 ÷ 경고 초")]
    public float walkMeters = 4f;
    public float caughtAfter = 1.0f;
    [Tooltip("기준 눈높이보다 이만큼 낮으면 숨음(m)")]
    public float crouchDrop = 0.20f;
    public float boardDistance = 0.30f;
    public float boardAngle = 60f;
    [Tooltip("매대에서 손님 쪽으로 향하는 고정 방향")]
    public Vector3 streetDirection = Vector3.forward;
    public float boardReturnDelay = 1f;

    [Header("전화")]
    public float callAt = 55f;
    public float ringSeconds = 8f;
    public float missedGap = 2f;
    public float answerDistance = 0.20f;
    public float answerHold = 0.3f;
    public float earDistance = 0.45f;
    public float earAwayLimit = 2.0f;
    public float lineSeconds = 2f;
    public float bellWindow = 4f;
    public float bellBlinkFrom = 2f;
    [Tooltip("컨트롤러와 벨 윗면 거리(m)")]
    public float bellDistance = 0.08f;
    public float phoneReturnDelay = 1f;

    [Header("통화 말풍선")]
    [Tooltip("아래 말풍선 가운데. 글자판 바로 위 앞 가림판 안쪽")]
    public Vector3 chatAnchor = new Vector3(0f, 1.29f, 0.665f);
    public Vector2 bubbleSize = new Vector2(0.36f, 0.075f);
    public float bubbleGap = 0.09f;
    public float bubbleShift = 0.07f;   // 지은은 왼쪽, 나는 오른쪽으로 비켜 섬
    public Color jieunColor = new Color(1f, 0.82f, 0.89f);
    public Color duColor = new Color(1f, 0.95f, 0.66f);
    public Color awayColor = new Color(1f, 0.55f, 0.55f);

    [Header("안내 카드 색")]
    public Color warnRed = new Color(0.93f, 0.27f, 0.32f);
    public Color infoWhite = new Color(0.95f, 0.95f, 0.95f);
    public Color okGreen = new Color(0.33f, 0.78f, 0.45f);

    [Header("타이머 배지")]
    [Tooltip("안내 카드 오른쪽 위 모서리에 걸침(오른쪽 봉투에 가리지 않게)")]
    public Vector3 timerPosition = new Vector3(0.25f, 1.215f, 0.683f);
    public float timerRadius = 0.042f;

    [Header("진동")]
    public float midAmplitude = 0.5f;
    public float strongAmplitude = 1f;
    public float hapticSeconds = 0.3f;

    [Header("그림")]
    public Font font;
    public Material lineMaterial;
    public Material overlayMaterial;    // JE_Overlay (URP Unlit 투명)

    [Header("소리")]
    public AudioClip heels;             // loop_heels_footsteps
    public AudioClip alarm;             // sfx_warning_alarm
    public AudioClip beep;              // sfx_countdown_beep
    public AudioClip heartbeat;         // loop_heartbeat
    public AudioClip sigh;              // sfx_relieved_sigh
    public AudioClip vHuh;              // voice_temp_jieun_06 "어…?"
    public AudioClip ringtone;          // loop_phone_ringtone
    public AudioClip sms;               // sfx_sms_alert
    public AudioClip bell;              // sfx_desk_bell
    public AudioClip success;           // sfx_success_jingle
    public AudioClip vWhere;            // voice_temp_jieun_01 "자기 어디야?"
    public AudioClip vSizzle;           // voice_temp_jieun_02 "근데 지글지글 무슨 소리야?"
    public AudioClip vBye;              // voice_temp_jieun_03 "고생해♥ 일찍 와."
    public AudioClip vHello;            // voice_temp_jieun_04 "여보세요? 자기야?"
    public AudioClip vHoney;            // voice_temp_jieun_05 "…자기?"
    public AudioClip vOvertime;         // voice_temp_du_01 "응, 회사. 오늘도 야근이야."
    public AudioClip vMicrowave;        // voice_temp_du_02 "아, 탕비실 전자레인지야."

    Transform cam;
    XRGrabInteractable boardGrab;
    Vector3 boardHomePos;
    Quaternion boardHomeRot;
    float boardReleasedAt = -1f;
    Renderer boardRenderer;

    XRGrabInteractable phoneGrab;
    Vector3 phoneHomePos;
    Quaternion phoneHomeRot;
    Renderer bellRenderer;

    AudioSource sfx, loop, walk, ring, voice;
    TextMesh boardTitle, boardBody, headText, hiddenIcon, phoneText, phoneArrow;
    LineRenderer headRing, boardGlow, phoneRing, bellRing;
    string hint;                        // 통화 중 글자판 안내(벨 치기 등)
    Bubble[] chat;
    Transform timerRoot, boardCard;
    MeshRenderer boardPill;
    LineRenderer timerArc;
    TextMesh timerText;
    int timerShown = -1;
    float timerChangedAt;                      // 통화 말풍선 2칸: 0 = 아래(최신), 1 = 위
    float earAway;
    bool atEar;
    MeshRenderer vignette;
    Coroutine running;
    float prevElapsed = -1f;

    void Awake()
    {
        if (!xrOrigin) xrOrigin = FindFirstObjectByType<XROrigin>();
        cam = xrOrigin.Camera.transform;
        if (!jieun) jieun = GameObject.Find("Jieun_Base").transform;
        if (!pathStart) pathStart = GameObject.Find("JieunPath_Start").transform;
        if (!pathEnd) pathEnd = GameObject.Find("JieunPath_End").transform;
        if (!menuBoard) menuBoard = GameObject.Find("MenuBoard").transform;
        if (!textBoard) textBoard = GameObject.Find("TextBoard").transform;
        if (!phone) phone = GameObject.Find("Phone_Stall").transform;
        if (!deskBell) deskBell = GameObject.Find("DeskBell_Tripo").transform;
        if (!leftHand) leftHand = FindHand("Left Controller");
        if (!rightHand) rightHand = FindHand("Right Controller");

        boardGrab = MakeGrabbable(menuBoard);
        boardRenderer = menuBoard.GetComponentInChildren<Renderer>();
        boardHomePos = menuBoard.position;
        boardHomeRot = menuBoard.rotation;
        boardGrab.selectEntered.AddListener(_ => boardReleasedAt = -1f);
        boardGrab.selectExited.AddListener(_ => boardReleasedAt = Time.time);

        phoneGrab = MakeGrabbable(phone);
        phoneHomePos = phone.position;
        phoneHomeRot = phone.rotation;
        bellRenderer = deskBell.GetComponentInChildren<Renderer>();

        sfx = MakeSource(transform, false, 0f);
        voice = MakeSource(transform, false, 0f);
        ring = MakeSource(phone, true, 1f);
        loop = MakeSource(transform, true, 0f);
        walk = MakeSource(jieun, true, 1f);

        // 글자판: 앞 가림판 안쪽 면. 서 있을 때나 숨었을 때나 정면에 보인다.
        // 안내 카드: 어두운 둥근 카드 + 색 알약 제목 + 크림색 설명. 글자판(TextBoard) 위에 겹친다
        boardCard = new GameObject("JieunBoardCard").transform;
        boardCard.SetParent(transform, false);
        boardCard.position = textBoard.position - Vector3.forward * 0.008f;
        var card = MakeQuad("Card", boardCard, new Material(overlayMaterial) { mainTexture = RoundedRect(256, 96, 28), renderQueue = 2997, color = new Color(0.17f, 0.15f, 0.22f, 0.97f) });
        card.transform.localScale = new Vector3(0.52f, 0.19f, 1f);
        boardPill = MakeQuad("Pill", boardCard, new Material(overlayMaterial) { mainTexture = RoundedRect(256, 48, 24), renderQueue = 2998 });
        boardPill.transform.localScale = new Vector3(0.34f, 0.062f, 1f);
        boardPill.sortingOrder = 1;
        boardTitle = MakeText("Title", boardCard, Vector3.zero, 0.0052f, Color.white);
        boardBody = MakeText("Body", boardCard, Vector3.zero, 0.0049f, Color.white);
        // 지은 머리 위: 경고 링·느낌표·눈·체크
        headText = MakeText("JieunHeadText", transform, Vector3.zero, 0.02f, Color.red);
        headRing = MakeLine("JieunHeadRing", transform, 40, true, 0.025f, Color.red);
        boardGlow = MakeLine("MenuBoardGlow", menuBoard, 4, true, 0.012f, new Color(1f, 0.85f, 0.2f));
        var c = menuBoard.GetComponent<BoxCollider>();
        float hy = c.size.y * 0.55f, hz = c.size.z * 0.55f;
        boardGlow.useWorldSpace = false;
        boardGlow.SetPositions(new[] { new Vector3(0, -hy, -hz), new Vector3(0, hy, -hz), new Vector3(0, hy, hz), new Vector3(0, -hy, hz) });

        // 폰: 화면 글자, 위 화살표, 줄어드는 링. 탁상 벨: 빛나는 링
        // 폰 화면 글자는 폰 위에 떠서 늘 나를 본다(거치대 폰 화면이 플레이어 쪽을 보지 않음)
        phoneText = MakeText("PhoneScreenText", transform, Vector3.zero, 0.003f, Color.white);
        phoneArrow = MakeText("PhoneArrow", transform, phoneHomePos + Vector3.up * 0.17f, 0.006f, Color.yellow);
        phoneArrow.text = "▼";
        phoneRing = MakeLine("PhoneRing", transform, 40, true, 0.008f, Color.yellow);
        phoneRing.transform.position = phoneHomePos;
        bellRing = MakeLine("DeskBellRing", transform, 40, true, 0.008f, Color.yellow);
        bellRing.transform.SetPositionAndRotation(BellTop(), Quaternion.Euler(90f, 0f, 0f));
        bellRing.transform.localScale = Vector3.one * 0.5f;   // 반지름 0.15 × 0.5 = 7.5cm

        // 통화 말풍선: 글자판 위, 앞 가림판 안쪽에 메신저처럼 쌓인다
        var bubbleMat = new Material(overlayMaterial) { mainTexture = RoundedRect(256, 64, 26), renderQueue = 2999 }; // 글자(3000)보다 먼저
        chat = new[] { MakeBubble(bubbleMat), MakeBubble(bubbleMat) };

        // 타이머 배지: 어두운 원판 + 줄어드는 링 + 큰 숫자
        timerRoot = new GameObject("TimerBadge").transform;
        timerRoot.SetParent(transform, false);
        timerRoot.position = timerPosition;
        var disc = MakeQuad("Disc", timerRoot, new Material(overlayMaterial) { mainTexture = RoundedRect(128, 128, 64), renderQueue = 2999, color = new Color(0.08f, 0.08f, 0.1f, 0.9f) });
        disc.transform.localScale = Vector3.one * timerRadius * 2.5f;
        timerArc = MakeLine("Arc", timerRoot, 2, false, 0.012f, Color.yellow);
        timerArc.transform.localPosition = new Vector3(0f, 0f, -0.002f);
        timerArc.sortingOrder = 1;
        timerText = MakeText("Number", timerRoot, Vector3.zero, 0.009f, Color.yellow);
        timerText.transform.localPosition = new Vector3(0f, 0f, -0.004f);

        // 화면 가장자리(숨음 = 어둡게, 들킬 듯 = 빨갛게)와 "숨음" 아이콘
        // URP Unlit 투명 머티리얼(JE_Overlay)을 쓴 사각형. 내장 스프라이트·UI 셰이더는 검정이 안 섞였다.
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(quad.GetComponent<Collider>());
        quad.name = "JieunVignette";
        quad.transform.SetParent(cam, false);
        quad.transform.localPosition = Vector3.forward * 0.2f;
        vignette = quad.GetComponent<MeshRenderer>();
        vignette.sharedMaterial = new Material(overlayMaterial) { mainTexture = Vignette(128) };
        hiddenIcon = MakeText("JieunHiddenIcon", cam, Vector3.zero, 0.0016f, new Color(0.6f, 0.9f, 1f));
        hiddenIcon.transform.localPosition = new Vector3(0f, 0.05f, 0.19f);
        hiddenIcon.transform.localRotation = Quaternion.identity;
        hiddenIcon.text = "숨음";

        jieun.gameObject.SetActive(false);
        Clear();
    }

    HapticImpulsePlayer FindHand(string name)
    {
        foreach (var h in xrOrigin.GetComponentsInChildren<HapticImpulsePlayer>(true))
            if (h.name == name) return h;
        return null;
    }

    void Update()
    {
        if (boardReleasedAt >= 0f && Time.time - boardReleasedAt >= boardReturnDelay)
        {
            menuBoard.SetPositionAndRotation(boardHomePos, boardHomeRot);
            boardReleasedAt = -1f;
        }

        if (phoneText.text != "")
        {
            Vector3 p = phone.position + Vector3.up * 0.11f;
            phoneText.transform.SetPositionAndRotation(p, Quaternion.LookRotation(p - cam.position));
        }

        if (Shop.Phase != ShopPhase.Business)
        {
            if (running != null) Stop();
            prevElapsed = -1f;
            return;
        }

        // 시각을 지나는 순간 한 번 시작한다. 1초 넘게 건너뛴 시각(테스트 키)은 시작하지 않는다.
        float t = businessSeconds - Shop.TimeLeft;
        if (Crossed(pass1At, t)) Begin(PassBy(pass1Warn, true));
        if (Crossed(pass2At, t)) Begin(PassBy(pass2Warn, false));
        if (Crossed(callAt, t)) Begin(Call());
        prevElapsed = t;
    }

    bool Crossed(float at, float t) => prevElapsed >= 0f && prevElapsed < at && t >= at && t - at < 1f;

    void Begin(IEnumerator routine)
    {
        if (running != null) Stop();
        running = StartCoroutine(routine);
    }

    void Stop()
    {
        if (running != null) StopCoroutine(running);
        running = null;
        Clear();
    }

    void Clear()
    {
        loop.Stop();
        walk.Stop();
        Board("", Color.clear);
        headText.text = "";
        headRing.enabled = false;
        ring.Stop();
        voice.Stop();
        phoneText.text = "";
        phoneArrow.gameObject.SetActive(false);
        phoneRing.enabled = false;
        bellRing.enabled = false;
        ClearChat();
        HideTimer();
        boardGlow.enabled = false;
        vignette.enabled = false;
        hiddenIcon.gameObject.SetActive(false);
        if (Shop.Phase != ShopPhase.Result)
        {
            jieun.gameObject.SetActive(false);
            Shop.EventActive = false;
            if (!phoneGrab.isSelected) phone.SetPositionAndRotation(phoneHomePos, phoneHomeRot);
        }
    }

    // ── 지나가기 ──────────────────────────────────────

    IEnumerator PassBy(float warn, bool first)
    {
        Shop.EventActive = true;
        Vector3 center = (pathStart.position + pathEnd.position) * 0.5f;
        Vector3 dir = (pathEnd.position - pathStart.position).normalized;
        jieun.position = center - dir * walkMeters;
        jieun.rotation = Quaternion.LookRotation(dir);
        jieun.gameObject.SetActive(true);

        // 1. 경고: 걸어옴, 경고 링·느낌표, 메뉴판 테두리 빛, 3·2·1, 발소리·경고음·양손 진동
        string guide = first ? "지은이다!\n무릎을 굽혀 몸을 낮추거나\n메뉴판으로 얼굴을 가려요" : "지은이다!\n몸을 낮춰!";
        walk.clip = heels; walk.Play();
        sfx.PlayOneShot(alarm);
        Buzz(leftHand, midAmplitude); Buzz(rightHand, midAmplitude);
        headRing.enabled = true;
        headRing.startColor = headRing.endColor = Color.red;
        boardGlow.enabled = true;
        float speed = walkMeters / warn;
        int lastCount = -1;
        for (float e = 0f; e < warn; e += Time.deltaTime)
        {
            jieun.position = Vector3.MoveTowards(jieun.position, center, speed * Time.deltaTime);
            int count = Mathf.CeilToInt(warn - e);
            if (count <= 3 && count != lastCount) { sfx.PlayOneShot(beep); lastCount = count; }
            Board(guide, warnRed);
            if (count <= 3) ShowTimer(warn - e, 3f, warnRed); else HideTimer();
            Head("!", Color.red);
            ShowHidden(Hidden(), false);
            yield return null;
        }
        jieun.position = center;
        walk.Stop();

        // 2. 보는 구간: 포장마차 쪽을 봄, 안 숨은 시간이 1.0초 이어지면 들킴
        Vector3 look = cam.position - jieun.position; look.y = 0f;
        jieun.rotation = Quaternion.LookRotation(look);
        headRing.startColor = headRing.endColor = Color.white; // 눈: 흰 링 + 검은 눈동자
        float exposed = 0f;
        bool wasHidden = true;
        for (float e = 0f; e < lookSeconds; e += Time.deltaTime)
        {
            bool hidden = Hidden();
            if (!hidden && wasHidden)
            {
                // 안 숨는 순간: "어…?", 심장 소리, 빨간 테두리, 강한 진동
                sfx.PlayOneShot(vHuh);
                loop.clip = heartbeat; loop.Play();
                Buzz(leftHand, strongAmplitude); Buzz(rightHand, strongAmplitude);
            }
            if (hidden && !wasHidden) loop.Stop();
            wasHidden = hidden;
            exposed = hidden ? 0f : exposed + Time.deltaTime;
            if (exposed >= caughtAfter) { Caught("숨지 않았어요"); yield break; }

            Board(hidden ? "지은이 보고 있어요\n그대로 숨어 있어요" : "어…? 들킨다!\n얼른 숨어요", hidden ? infoWhite : warnRed);
            ShowTimer(lookSeconds - e, lookSeconds, hidden ? infoWhite : warnRed);
            Head("●", Color.black);
            ShowHidden(hidden, !hidden);
            yield return null;
        }
        loop.Stop();

        HideTimer();

        // 3. 떠남: 오른쪽으로 걸어 나감, "휴~", 초록 체크, "지나갔다!"
        jieun.rotation = Quaternion.LookRotation(dir);
        walk.Play();
        sfx.PlayOneShot(sigh);
        headRing.enabled = false;
        boardGlow.enabled = false;
        vignette.enabled = false;
        hiddenIcon.gameObject.SetActive(false);
        Board("√ 지나갔다!\n휴~ 계속 구워요", okGreen);
        for (float e = 0f; e < leaveSeconds; e += Time.deltaTime)
        {
            jieun.position = Vector3.MoveTowards(jieun.position, pathEnd.position, walkMeters / leaveSeconds * Time.deltaTime);
            Head("√", Color.green);
            yield return null;
        }
        running = null;
        Clear();
    }

    // ── 전화 ──────────────────────────────────────────

    IEnumerator Call()
    {
        Shop.EventActive = true;

        // 1·2. 울림 8초 → 부재중 1, 2초 → 다시 울림 8초 "마지막!" → 못 받으면 들킴
        bool answered = false;
        for (int n = 0; n < 2 && !answered; n++)
        {
            ring.clip = ringtone;
            ring.volume = n == 0 ? 0.7f : 1f;
            ring.Play();
            phoneArrow.gameObject.SetActive(true);
            phoneRing.enabled = true;
            phoneText.color = Color.white;
            phoneText.text = n == 0 ? "♥\n지은\n받기  끊기" : "♥\n지은\n마지막!";
            Board(n == 0 ? "♥ 지은 전화!\n왼쪽 폰을 잡아 귀에 대요" : "마지막 전화!\n지금 안 받으면 들켜요", warnRed);
            Buzz(leftHand, midAmplitude);
            bool buzzed2 = false;
            float held = 0f;
            for (float e = 0f; e < ringSeconds; e += Time.deltaTime)
            {
                if (!buzzed2 && e >= 0.6f) { Buzz(leftHand, midAmplitude); buzzed2 = true; }
                if (!phoneGrab.isSelected)
                    phone.rotation = phoneHomeRot * Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 50f) * 8f);
                phoneRing.transform.rotation = Quaternion.LookRotation(phoneHomePos - cam.position);
                phoneRing.transform.localScale = Vector3.one * Mathf.Lerp(0.1f, 0.8f, 1f - e / ringSeconds);
                phoneArrow.transform.rotation = Quaternion.LookRotation(phoneArrow.transform.position - cam.position);
                held = PhoneNear(answerDistance) ? held + Time.deltaTime : 0f;
                if (held >= answerHold) { answered = true; break; }
                yield return null;
            }
            ring.Stop();
            phoneArrow.gameObject.SetActive(false);
            phoneRing.enabled = false;
            if (!phoneGrab.isSelected) phone.rotation = phoneHomeRot;
            if (answered || n == 1) break;

            sfx.PlayOneShot(sms);
            phoneText.text = "부재중 1\n지은:\n왜 안 받아?";
            Board("부재중 1\n곧 다시 걸려 와요", infoWhite);
            Say(true, "(문자) 왜 안 받아?", jieunColor);
            yield return new WaitForSeconds(missedGap);
        }
        if (!answered) { Caught("전화를 안 받았어요"); yield break; }

        // 3. 통화 0~6초: 녹음 대사 2초씩. 통화 끝까지 귀에서 45cm 밖 2.0초면 들킴
        phoneText.text = "";
        earAway = 0f;
        atEar = true;
        ClearChat();
        hint = "";
        yield return Talk(vWhere, true, "자기 어디야?", lineSeconds);
        yield return Talk(vOvertime, false, "응, 회사. 오늘도 야근이야.", lineSeconds);
        yield return Talk(vSizzle, true, "근데 지글지글 무슨 소리야?", lineSeconds);

        // 4. 둘러대기: 질문 뒤 4초 동안만 두 컨트롤러와 벨 윗면 거리를 본다
        bellRing.enabled = true;
        bool hit = false, honey = false;
        for (float e = 0f; e < bellWindow && Shop.Phase == ShopPhase.Business; e += Time.deltaTime)
        {
            float left = bellWindow - e;
            if (left <= bellBlinkFrom && !honey) { voice.PlayOneShot(vHoney); Say(true, "…자기?", jieunColor); honey = true; }
            bool red = left <= bellBlinkFrom && Mathf.Repeat(Time.time, 0.3f) < 0.15f;
            bellRing.startColor = bellRing.endColor = red ? Color.red : Color.yellow;
            hint = "탁상 벨을 쳐요!\n전자레인지 소리로 둘러대요";
            ShowTimer(left, bellWindow, warnRed);
            ShowTalk();
            if (BellHit()) { hit = true; break; }
            yield return null;
        }
        bellRing.enabled = false;
        HideTimer();
        if (Shop.Phase != ShopPhase.Business) yield break;
        if (!hit) { Caught("전자레인지 핑계를 못 댔어요"); yield break; }

        voice.Stop();
        AudioSource.PlayClipAtPoint(bell, deskBell.position);
        hint = "띵!\n전자레인지 소리 성공";
        yield return Talk(vMicrowave, false, "아, 탕비실 전자레인지야.", lineSeconds);
        hint = "";
        yield return Talk(vBye, true, "고생해♥ 일찍 와.", lineSeconds);

        // 5. 끝: "통화 성공!", 1초 뒤 폰이 거치대로, EventActive = false
        sfx.PlayOneShot(success);
        phoneText.text = "";
        Board("√ 통화 성공!\n들키지 않았어요", okGreen);
        yield return new WaitForSeconds(phoneReturnDelay);
        if (phoneGrab.isSelected) phoneGrab.interactionManager.CancelInteractableSelection((UnityEngine.XR.Interaction.Toolkit.Interactables.IXRSelectInteractable)phoneGrab);
        phone.SetPositionAndRotation(phoneHomePos, phoneHomeRot);
        Shop.EventActive = false;
        yield return new WaitForSeconds(1f);
        running = null;
        Clear();
    }

    // 대사 하나를 틀고 seconds 동안 귀 대기를 본다
    IEnumerator Talk(AudioClip clip, bool jieunSide, string line, float seconds)
    {
        if (Shop.Phase != ShopPhase.Business) yield break;
        voice.PlayOneShot(clip);
        Say(jieunSide, line, jieunSide ? jieunColor : duColor);
        for (float e = 0f; e < seconds && Shop.Phase == ShopPhase.Business; e += Time.deltaTime)
        {
            ShowTalk();
            yield return null;
        }
    }

    // 통화 중 매 프레임: 귀에서 떨어지면 "여보세요? 자기야?", 2.0초 이어지면 들킴. 대사는 말풍선, 안내는 글자판
    void ShowTalk()
    {
        bool near = PhoneNear(earDistance);
        if (!near && atEar) { voice.PlayOneShot(vHello); Say(true, "여보세요? 자기야?", awayColor); Buzz(leftHand, midAmplitude); }
        atEar = near;
        earAway = near ? 0f : earAway + Time.deltaTime;
        if (earAway >= earAwayLimit) { Caught("폰을 귀에서 뗐어요"); return; }
        phoneText.color = Color.red;
        phoneText.text = near ? "" : "여보세요?\n자기야?";
        if (near) Board(hint, hint.StartsWith("띵") ? okGreen : warnRed);
        else Board("폰을 귀에 대요!\n2초 넘게 떼면 들켜요", warnRed);
    }

    bool PhoneNear(float meters) => phoneGrab.isSelected && Vector3.Distance(phone.position, cam.position) <= meters;

    Vector3 BellTop() => bellRenderer.bounds.center + Vector3.up * bellRenderer.bounds.extents.y;

    bool BellHit()
    {
        Vector3 top = BellTop();
        return (leftHand && Vector3.Distance(leftHand.transform.position, top) <= bellDistance)
            || (rightHand && Vector3.Distance(rightHand.transform.position, top) <= bellDistance);
    }

    // 둘 중 하나만 맞아도 숨음: 머리 높이, 또는 메뉴판으로 얼굴 가림(고개 방향은 보지 않음)
    public bool Hidden()
    {
        if (xrOrigin.CameraInOriginSpaceHeight <= Shop.BaseEyeHeight - crouchDrop) return true;
        if (!boardGrab.isSelected) return false;
        Vector3 toBoard = boardRenderer.bounds.center - cam.position;
        return toBoard.magnitude <= boardDistance && Vector3.Angle(streetDirection, toBoard) <= boardAngle;
    }

    void ShowHidden(bool hidden, bool danger)
    {
        vignette.enabled = hidden || danger;
        vignette.sharedMaterial.color = danger ? new Color(1f, 0f, 0f, 0.8f) : new Color(0f, 0f, 0f, 0.95f);
        hiddenIcon.gameObject.SetActive(hidden);
        // 화면 크기에 맞춘다(VR은 FOV가 다름)
        var c = xrOrigin.Camera;
        float h = 2f * 0.2f * Mathf.Tan(c.fieldOfView * 0.5f * Mathf.Deg2Rad);
        vignette.transform.localScale = new Vector3(h * c.aspect, h, 1f);
    }

    void Head(string symbol, Color color)
    {
        Vector3 p = jieun.position + Vector3.up * 1.7f;
        Quaternion face = Quaternion.LookRotation(p - cam.position);
        headText.transform.SetPositionAndRotation(p, face);
        headText.text = symbol;
        headText.color = color;
        headRing.transform.SetPositionAndRotation(p + Vector3.up * 0.05f, face);
    }

    void Caught(string reason)
    {
        Debug.Log($"[Jieun] 들킴: {reason}");
        running = null;
        Shop.Caught(reason);
        Clear();
    }

    void Buzz(HapticImpulsePlayer hand, float amplitude)
    {
        if (hand) hand.SendHapticImpulse(amplitude, hapticSeconds);
    }

    // ── 안내 카드 ──────────────────────────────────

    // 첫 줄 = 알약 제목, 나머지 = 설명. 빈 글이면 카드를 숨긴다
    void Board(string text, Color accent)
    {
        if (boardCard == null) return;
        boardCard.gameObject.SetActive(!string.IsNullOrEmpty(text));
        if (string.IsNullOrEmpty(text)) return;
        int cut = text.IndexOf('\n');
        string title = cut < 0 ? text : text.Substring(0, cut);
        string body = cut < 0 ? "" : text.Substring(cut + 1);
        float titleY = body == "" ? 0f : 0.045f;
        boardPill.transform.localPosition = new Vector3(0f, titleY, -0.001f);
        boardPill.sharedMaterial.color = accent;
        boardTitle.transform.localPosition = new Vector3(0f, titleY, -0.003f);
        boardTitle.text = title;
        // 밝은 색 알약에는 어두운 글자
        boardTitle.color = accent.r * 0.3f + accent.g * 0.59f + accent.b * 0.11f > 0.65f ? new Color(0.15f, 0.12f, 0.1f) : Color.white;
        boardBody.transform.localPosition = new Vector3(0f, -0.035f, -0.003f);
        boardBody.text = body;
    }

    // ── 타이머 배지 ──────────────────────────────────

    // left초 남음 / total초 중. 링은 12시 방향에서 시계 방향으로 줄어든다. 숫자가 바뀌면 톡 튄다
    void ShowTimer(float left, float total, Color color)
    {
        timerRoot.gameObject.SetActive(true);
        int n = Mathf.Max(1, Mathf.CeilToInt(left));
        if (n != timerShown) { timerShown = n; timerChangedAt = Time.time; }
        timerText.text = n.ToString();
        timerText.color = color;
        timerText.transform.localScale = Vector3.one * (1f + 0.35f * Mathf.Clamp01(1f - (Time.time - timerChangedAt) * 5f));

        float frac = Mathf.Clamp01(left / total);
        int points = Mathf.Max(2, Mathf.RoundToInt(48 * frac) + 1);
        timerArc.positionCount = points;
        for (int i = 0; i < points; i++)
        {
            float a = Mathf.PI * 0.5f - frac * Mathf.PI * 2f * i / (points - 1);
            timerArc.SetPosition(i, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * timerRadius);
        }
        timerArc.startColor = timerArc.endColor = color;
    }

    void HideTimer()
    {
        if (timerRoot == null) return;
        timerRoot.gameObject.SetActive(false);
        timerShown = -1;
    }

    // ── 통화 말풍선 ──────────────────────────────────

    class Bubble
    {
        public Transform root, tail;
        public MeshRenderer bg, tailBg;
        public TextMesh text;
        public bool jieunSide;
        public string line;
        public Color color;
    }

    Bubble MakeBubble(Material shared)
    {
        var b = new Bubble { root = new GameObject("CallBubble").transform };
        b.root.SetParent(transform, false);
        var mat = new Material(shared);
        b.bg = MakeQuad("Bg", b.root, mat);
        b.bg.transform.localScale = new Vector3(bubbleSize.x, bubbleSize.y, 1f);
        b.tailBg = MakeQuad("Tail", b.root, mat);
        b.tail = b.tailBg.transform;
        b.tail.localScale = Vector3.one * 0.022f;
        b.tail.localRotation = Quaternion.Euler(0f, 0f, 45f);
        b.tailBg.sortingOrder = -1;     // 꼬리는 말풍선 몸통 뒤
        b.text = MakeText("Text", b.root, Vector3.zero, 0.0034f, new Color(0.15f, 0.12f, 0.12f));
        b.text.transform.localPosition = new Vector3(0f, 0f, -0.003f);
        b.text.richText = true;
        b.root.gameObject.SetActive(false);
        return b;
    }

    static MeshRenderer MakeQuad(string name, Transform parent, Material mat)
    {
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(q.GetComponent<Collider>());
        q.name = name;
        q.transform.SetParent(parent, false);
        var r = q.GetComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        return r;
    }

    // 새 말을 아래 칸에, 이전 말은 위 칸으로 올린다
    void Say(bool jieunSide, string line, Color color)
    {
        if (chat[0].line != null) Show(chat[1], chat[0].jieunSide, chat[0].line, chat[0].color, 1);
        Show(chat[0], jieunSide, line, color, 0);
    }

    void Show(Bubble b, bool jieunSide, string line, Color color, int slot)
    {
        b.jieunSide = jieunSide;
        b.line = line;
        b.color = color;
        float side = jieunSide ? -1f : 1f;
        b.root.SetPositionAndRotation(chatAnchor + new Vector3(side * bubbleShift, slot * bubbleGap, 0f), Quaternion.identity);
        b.tail.localPosition = new Vector3(side * (bubbleSize.x * 0.5f - 0.03f), -bubbleSize.y * 0.5f, 0.001f);
        b.bg.sharedMaterial.color = color;
        string name = jieunSide ? "<color=#c2185b>♥ 지은</color>" : "<color=#7a5c00>나</color>";
        b.text.text = name + "  " + line;
        b.root.gameObject.SetActive(true);
    }

    void ClearChat()
    {
        if (chat == null) return;
        foreach (var b in chat) { b.line = null; b.root.gameObject.SetActive(false); }
    }

    // 둥근 모서리 사각형(가장자리 1px 부드럽게)
    static Texture2D RoundedRect(int w, int h, int radius)
    {
        var tex = new Texture2D(w, h) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float cx = Mathf.Clamp(x, radius, w - 1 - radius), cy = Mathf.Clamp(y, radius, h - 1 - radius);
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(radius - d)));
        }
        tex.Apply();
        return tex;
    }

    // ── 만들기 도우미 ──────────────────────────────────

    static XRGrabInteractable MakeGrabbable(Transform t)
    {
        var grab = t.GetComponent<XRGrabInteractable>();
        if (!grab) grab = t.gameObject.AddComponent<XRGrabInteractable>(); // Rigidbody도 같이 붙음
        var rb = t.GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        grab.throwOnDetach = false;
        return grab;
    }

    static AudioSource MakeSource(Transform parent, bool isLoop, float spatial)
    {
        var s = new GameObject("JieunAudio").AddComponent<AudioSource>();
        s.transform.SetParent(parent, false);
        s.playOnAwake = false;
        s.loop = isLoop;
        s.spatialBlend = spatial;
        return s;
    }

    TextMesh MakeText(string name, Transform parent, Vector3 pos, float size, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        var tm = go.AddComponent<TextMesh>();
        tm.font = font;
        var mr = go.GetComponent<MeshRenderer>();
        mr.sharedMaterial = font.material;
        mr.sortingOrder = 2;            // 글자는 카드·말풍선·알약(0·1) 위에. 투명끼리는 거리순이라 직접 정한다
        tm.fontSize = 64;
        tm.characterSize = size;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = color;
        return tm;
    }

    LineRenderer MakeLine(string name, Transform parent, int points, bool closed, float width, Color color)
    {
        var lr = new GameObject(name).AddComponent<LineRenderer>();
        lr.transform.SetParent(parent, false);
        lr.sharedMaterial = lineMaterial;
        lr.loop = closed;
        lr.useWorldSpace = false;
        lr.widthMultiplier = width;
        lr.startColor = lr.endColor = color;
        lr.positionCount = points;
        for (int i = 0; i < points; i++)
        {
            float a = i * Mathf.PI * 2f / points;
            lr.SetPosition(i, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.15f);
        }
        return lr;
    }

    // 가운데는 투명, 가장자리로 갈수록 진해지는 사각 비네트
    static Texture2D Vignette(int size)
    {
        var tex = new Texture2D(size, size) { wrapMode = TextureWrapMode.Clamp };
        float c = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float d = Mathf.Max(Mathf.Abs(x - c), Mathf.Abs(y - c)) / c;
            tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.InverseLerp(0.25f, 0.85f, d)));
        }
        tex.Apply();
        return tex;
    }
}
