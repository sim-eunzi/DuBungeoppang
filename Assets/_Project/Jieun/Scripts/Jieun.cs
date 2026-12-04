using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;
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

    Transform cam;
    XRGrabInteractable boardGrab;
    Vector3 boardHomePos;
    Quaternion boardHomeRot;
    float boardReleasedAt = -1f;
    Renderer boardRenderer;

    AudioSource sfx, loop, walk;
    TextMesh boardText, headText, hiddenIcon;
    LineRenderer headRing, boardGlow;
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
        if (!leftHand) leftHand = FindHand("Left Controller");
        if (!rightHand) rightHand = FindHand("Right Controller");

        boardGrab = MakeGrabbable(menuBoard);
        boardRenderer = menuBoard.GetComponentInChildren<Renderer>();
        boardHomePos = menuBoard.position;
        boardHomeRot = menuBoard.rotation;
        boardGrab.selectEntered.AddListener(_ => boardReleasedAt = -1f);
        boardGrab.selectExited.AddListener(_ => boardReleasedAt = Time.time);

        sfx = MakeSource(transform, false, 0f);
        loop = MakeSource(transform, true, 0f);
        walk = MakeSource(jieun, true, 1f);

        // 글자판: 앞 가림판 안쪽 면. 서 있을 때나 숨었을 때나 정면에 보인다.
        boardText = MakeText("JieunBoardText", null, textBoard.position - Vector3.forward * 0.01f, 0.0064f, Color.white);
        // 지은 머리 위: 경고 링·느낌표·눈·체크
        headText = MakeText("JieunHeadText", transform, Vector3.zero, 0.02f, Color.red);
        headRing = MakeLine("JieunHeadRing", transform, 40, true, 0.025f, Color.red);
        boardGlow = MakeLine("MenuBoardGlow", menuBoard, 4, true, 0.012f, new Color(1f, 0.85f, 0.2f));
        var c = menuBoard.GetComponent<BoxCollider>();
        float hy = c.size.y * 0.55f, hz = c.size.z * 0.55f;
        boardGlow.useWorldSpace = false;
        boardGlow.SetPositions(new[] { new Vector3(0, -hy, -hz), new Vector3(0, hy, -hz), new Vector3(0, hy, hz), new Vector3(0, -hy, hz) });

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
        boardText.text = "";
        headText.text = "";
        headRing.enabled = false;
        headRing.enabled = false;
        boardGlow.enabled = false;
        vignette.enabled = false;
        hiddenIcon.gameObject.SetActive(false);
        if (Shop.Phase != ShopPhase.Result)
        {
            jieun.gameObject.SetActive(false);
            Shop.EventActive = false;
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
            boardText.color = Color.yellow;
            boardText.text = count <= 3 ? guide + "  " + count : guide;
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

            boardText.color = hidden ? Color.white : Color.red;
            boardText.text = (hidden ? "지은이 보고 있어요" : "어…? 숨어요!") + $"\n{lookSeconds - e:0.0}";
            Head("●", Color.black);
            ShowHidden(hidden, !hidden);
            yield return null;
        }
        loop.Stop();

        // 3. 떠남: 오른쪽으로 걸어 나감, "휴~", 초록 체크, "지나갔다!"
        jieun.rotation = Quaternion.LookRotation(dir);
        walk.Play();
        sfx.PlayOneShot(sigh);
        headRing.enabled = false;
        boardGlow.enabled = false;
        vignette.enabled = false;
        hiddenIcon.gameObject.SetActive(false);
        boardText.color = Color.green;
        boardText.text = "√ 지나갔다!";
        for (float e = 0f; e < leaveSeconds; e += Time.deltaTime)
        {
            jieun.position = Vector3.MoveTowards(jieun.position, pathEnd.position, walkMeters / leaveSeconds * Time.deltaTime);
            Head("√", Color.green);
            yield return null;
        }
        running = null;
        Clear();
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
        go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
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
