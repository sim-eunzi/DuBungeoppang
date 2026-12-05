using System;
using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;

// 시작 안내 15초 + 거실 4단계 → 포장마차(설계서 p4~8, 숫자 p26~27, 소리·표시 p28).
// INT_Prologue 프리팹의 루트를 거실 서는 자리(Living)에 놓는다. 루트의 앞(파랑 Z)이 TV 쪽.
// 같이 쓰는 값은 Shop.BaseEyeHeight, Shop.Phase만 쓴다.
// 테스트 키: P = 거실 건너뛰고 포장마차로(설계서 제안), Enter = 지금 기다리는 단계 넘기기.
public class Prologue : MonoBehaviour
{
    [Header("씬 물건 (비우면 이름으로 찾음)")]
    public XROrigin xrOrigin;
    public Transform standPoint;        // "StandPoint" 포장마차 서는 자리
    public Transform remote;            // "Remote_TV"
    public Transform phone;             // "Phone_Living"

    [Header("프리팹 안")]
    public HeightCalibration height;
    public Renderer tvScreen;           // 16:9 Quad
    public TextMesh tvText;             // TV 가운데 큰 글자
    public TextMesh tvCaption;          // TV 아래쪽 띠 글자
    public TextMesh guideText;          // TV 아래 안내 판
    public Transform hint;              // 4초 안내 빛·화살표

    [Header("입력 (XRI Left/Right Interaction/Activate)")]
    public InputActionReference leftActivate;
    public InputActionReference rightActivate;

    [Header("그림")]
    public Texture coverImage;          // Cover_Pojangmacha
    public Texture controllerImage;     // Tutorial_Controller_Text
    public Texture newsImage;           // Story_News
    public Texture balanceImage;        // Story_Balance
    public Texture interviewImage;      // Story_Interview

    [Header("소리")]
    public AudioSource sfx;             // 위치 없는 효과음
    public AudioSource ambience;        // loop_livingroom_ambience
    public AudioSource ring;            // loop_phone_ringtone, 폰 위치로 옮김
    public AudioClip beep, remoteClick, newsSting, notify;

    [Header("시작 안내 (초)")]
    public float guideSeconds = 2f;
    public int countdown = 3;
    public float controlsSeconds = 8f;
    public float fadeSeconds = 1f;      // 어두워지기 1 + 밝아지기 1 = 페이드 2초
    public float virtualEyeHeight = 1.60f;

    [Header("거실 (초)")]
    public float hintAfter = 4f;
    public float autoAfter = 8f;
    public float newsSeconds = 8f;
    public float balanceSeconds = 6f;
    public float interviewSeconds = 8f;
    public float decisionSeconds = 4f;
    public int balanceFrom = 5000;      // 만 원
    public int balanceTo = 1500;

    [Header("진동 (약)")]
    public float hapticAmplitude = 0.3f;
    public float hapticSeconds = 0.1f;

    XRGrabInteractable remoteGrab, phoneGrab;
    TextMesh phoneText;
    Transform phoneVibrationTarget;
    Quaternion phoneRestRotation;
    bool ringing, tvTurnedOn, skipLiving, next;
    Color screenOff = Color.black;

    void Awake()
    {
        if (!xrOrigin) xrOrigin = FindFirstObjectByType<XROrigin>();
        if (!standPoint) standPoint = GameObject.Find("StandPoint").transform;
        if (!remote) remote = GameObject.Find("Remote_TV").transform;
        if (!phone) phone = GameObject.Find("Phone_Living").transform;
        height.xrOrigin = xrOrigin;

        remoteGrab = MakeGrabbable(remote);
        phoneGrab = MakeGrabbable(phone);
        remoteGrab.activated.AddListener(OnRemoteActivated);
        phoneVibrationTarget = phone.Find("Model");
        if (!phoneVibrationTarget) phoneVibrationTarget = phone;
        phoneRestRotation = phoneVibrationTarget.localRotation;
        ring.transform.SetParent(phone, false);
        phoneText = MakePhoneText();
        hint.gameObject.SetActive(false);
    }

    static XRGrabInteractable MakeGrabbable(Transform t)
    {
        if (t.TryGetComponent<XRGrabInteractable>(out var grab)) return grab;

        grab = t.gameObject.AddComponent<XRGrabInteractable>();
        var rb = t.GetComponent<Rigidbody>();
        rb.isKinematic = true;          // 탁자에 콜라이더가 없어서 놓으면 그 자리에 머물게
        rb.useGravity = false;
        grab.throwOnDetach = false;
        return grab;
    }

    // 폰 화면 위에 누운 글자. 폰을 잡고 내려다보면 읽힌다.
    TextMesh MakePhoneText()
    {
        var go = new GameObject("PhoneScreenText");
        go.transform.SetParent(phone, false);
        go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        float s = 1f / phone.lossyScale.y;
        go.transform.localScale = Vector3.one * s;
        go.transform.localPosition = new Vector3(0f, 0.008f * s, 0f);
        var tm = go.AddComponent<TextMesh>();
        tm.font = tvText.font;
        go.GetComponent<MeshRenderer>().sharedMaterial = tvText.font.material;
        tm.fontSize = 64;
        tm.characterSize = 0.002f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.text = "";
        return tm;
    }

    IEnumerator Start()
    {
        // 운영자가 메타 버튼으로 정면을 맞추면 사람이 Living의 앞(TV)을 보게 된다.
        xrOrigin.transform.SetPositionAndRotation(transform.position, transform.rotation);
        // 켜 두면 Gravity Provider가 높이를 보정한 XR Origin을 바닥으로 끌어내린다(설계서 p7).
        var locomotion = xrOrigin.GetComponentInChildren<LocomotionMediator>();
        if (locomotion) locomotion.gameObject.SetActive(false);
        Shop.Phase = ShopPhase.Intro;
        ambience.Play();

        // 시작 1: 대기 화면. 자동 진행 없음.
        ShowTV(coverImage, "두의 붕어빵 가게", "헤드셋을 쓰고\n트리거를 당기세요");
        Guide("");
        yield return null;
        while (!TriggerPressed() && !next) yield return null;
        next = false;

        // 시작 2: 안내 2초 + 3·2·1. 끝날 때 범위 밖이면 다시.
        while (true)
        {
            height.Begin();
            ShowTV(null, "똑바로 서서\n앞의 TV를 보세요", "");
            yield return Wait(guideSeconds);
            for (int i = countdown; i > 0; i--)
            {
                ShowTV(null, $"<size=250>{i}</size>", "똑바로 서서 앞의 TV를 보세요");
                sfx.PlayOneShot(beep);
                yield return Wait(1f);
            }
            if (height.InRange) break;
            Debug.Log($"[Prologue] 키 {height.Max:F2}m 범위 밖 → 다시");
            ShowTV(null, "다시 잴게요", "");
            yield return Wait(1f);
        }

        // 시작 3: 조작 그림 8초. 버튼으로 건너뛰지 않는다. 키는 이 동안에도 잰다.
        ShowTV(controllerImage, "", "");
        Guide("지은이 오면 몸을 낮추거나\n메뉴판으로 가려요");
        yield return Wait(controlsSeconds);
        Guide("");
        height.Stop();
        Shop.BaseEyeHeight = Mathf.Clamp(height.Max, height.minEye, height.maxEye);
        Debug.Log($"[Prologue] Shop.BaseEyeHeight = {Shop.BaseEyeHeight:F2}m");

        yield return ScreenFader.FadeOut(fadeSeconds);
        // 화면이 검을 때 한 번만: 가상 눈높이 1.60m
        xrOrigin.transform.position += Vector3.up * (virtualEyeHeight - Shop.BaseEyeHeight);
        ShowTV(null, "", "");
        if (skipLiving) { yield return GoToStall(); yield break; }
        yield return ScreenFader.FadeIn(fadeSeconds);

        // 1단계: 리모컨으로 TV 켜기
        Guide("리모컨을 잡고 검지 버튼을\n눌러 TV를 켜세요");
        yield return WaitAction(() => tvTurnedOn, remote);
        tvTurnedOn = true;  // 8초 자동 진행도 켠 것으로
        if (skipLiving) { yield return EndLiving(); yield break; }
        sfx.PlayOneShot(remoteClick);
        sfx.PlayOneShot(newsSting);
        Guide("");
        ShowTV(newsImage, "", "속보: 엔비디앙 43% 폭락");
        yield return Wait(newsSeconds);

        // 2단계: 울리는 폰 집기 → 잔고 6초
        Guide("울리는 휴대폰을 집으세요");
        ring.Play();
        ringing = true;
        yield return WaitAction(() => phoneGrab.isSelected, phone);
        ringing = false;
        ring.Stop();
        if (phoneVibrationTarget != phone || !phoneGrab.isSelected)
            phoneVibrationTarget.localRotation = phoneRestRotation;
        if (skipLiving) { yield return EndLiving(); yield break; }
        Guide("");
        bool onPhone = phoneGrab.isSelected;    // 8초 자동이면 TV에 같은 잔고
        for (float t = 0; t < balanceSeconds && !skipLiving; t += Time.deltaTime)
        {
            int won = Mathf.RoundToInt(Mathf.Lerp(balanceFrom, balanceTo, t / balanceSeconds));
            string s = $"<color=#60A5FA>잔고\n{won:N0}만 원</color>";
            if (onPhone) phoneText.text = s; else ShowTV(balanceImage, "", s);
            yield return null;
        }
        if (skipLiving) { yield return EndLiving(); yield break; }

        // 3단계: 지지직 → 인터뷰 8초
        phoneText.text = "";
        ShowTV(null, "지지직…", "");
        tvScreen.material.color = Color.gray;
        sfx.PlayOneShot(newsSting);
        yield return Wait(0.5f);
        ShowTV(interviewImage, "", "붕어빵으로 20억 번 사장님\n기자: \"비결이 뭡니까?\"");
        yield return Wait(interviewSeconds);
        if (skipLiving) { yield return EndLiving(); yield break; }

        // 4단계: 결심 4초
        sfx.PlayOneShot(notify);
        phoneText.text = "지은\n잔금일 60일 남았다♥";
        ShowTV(null, "<size=250>D-60</size>", "지은: 잔금일 60일 남았다♥\n모자란 돈 3,500만 원");
        yield return Wait(decisionSeconds);
        yield return EndLiving();
    }

    IEnumerator EndLiving()
    {
        ringing = false;
        ring.Stop();
        hint.gameObject.SetActive(false);
        yield return ScreenFader.FadeOut(fadeSeconds);
        yield return GoToStall();
    }

    // 화면이 검을 때 부른다. 손에서 놓게 하고, 포장마차 서는 자리로 옮기고, Tutorial로.
    IEnumerator GoToStall()
    {
        remoteGrab.enabled = false;
        phoneGrab.enabled = false;
        ambience.Stop();
        Guide("");
        ShowTV(null, "", "");
        phoneText.text = "";

        var cam = xrOrigin.Camera.transform;
        xrOrigin.MatchOriginUpCameraForward(Vector3.up, standPoint.forward);   // 보는 방향을 매대 쪽으로
        Vector3 d = standPoint.position - cam.position; d.y = 0;               // 높이는 그대로
        xrOrigin.transform.position += d;                                      // 카메라를 서는 자리 위로
        Shop.Phase = ShopPhase.Tutorial;
        Debug.Log("[Prologue] 포장마차 도착, Shop.Phase = Tutorial");
        yield return ScreenFader.FadeIn(fadeSeconds);
    }

    // 조작 단계: 4초면 빛·화살표, 8초면 자동 진행(설계서 p5).
    IEnumerator WaitAction(Func<bool> done, Transform target)
    {
        for (float t = 0; !done() && t < autoAfter && !skipLiving && !next; t += Time.deltaTime)
        {
            bool show = t >= hintAfter;
            hint.gameObject.SetActive(show);
            if (show) hint.position = target.position + Vector3.up * (0.15f + 0.03f * Mathf.Sin(Time.time * 6f));
            yield return null;
        }
        next = false;
        hint.gameObject.SetActive(false);
    }

    IEnumerator Wait(float seconds)
    {
        for (float t = 0; t < seconds && !next; t += Time.deltaTime) yield return null;
        next = false;
    }

    void OnRemoteActivated(ActivateEventArgs args)
    {
        if (tvTurnedOn) return;
        tvTurnedOn = true;
        if (args.interactorObject is XRBaseInputInteractor hand) hand.SendHapticImpulse(hapticAmplitude, hapticSeconds);
    }

    bool TriggerPressed() =>
        leftActivate.action.WasPressedThisFrame() || rightActivate.action.WasPressedThisFrame();

    void Update()
    {
        var k = Keyboard.current;
        if (k != null)
        {
            if (k.pKey.wasPressedThisFrame && Shop.Phase == ShopPhase.Intro) skipLiving = true;
            if (k.enterKey.wasPressedThisFrame) next = true;
        }
        if (ringing && !phoneGrab.isSelected)
            phoneVibrationTarget.localRotation = phoneRestRotation * Quaternion.Euler(0f, Mathf.Sin(Time.time * 60f) * 4f, 0f);
    }

    void ShowTV(Texture image, string text, string caption)
    {
        tvScreen.material.mainTexture = image;
        tvScreen.material.color = image ? Color.white : screenOff;
        tvText.text = text;
        tvCaption.text = caption;
        tvCaption.transform.parent.gameObject.SetActive(caption != "");  // 글자 뒤 어두운 띠
    }

    void Guide(string text)
    {
        guideText.text = text;
        guideText.transform.parent.gameObject.SetActive(text != "");
    }
}
