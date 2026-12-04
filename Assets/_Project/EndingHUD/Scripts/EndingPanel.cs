using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

// F6 장사가 끝난 뒤의 흐름. Shop.OnEnded(들켰는지, 이유)를 듣고 같이 쓰는 값은 읽기만 한다(설계서 p3~4, p20, p30~31).
//   시간 끝: "땡" + 양손 약 → 결과 카드 8초 → 엔딩 12초(3,500만 이상 = 본전 같은 소리, 미만 = 잔금 펑크)
//   들킴:   깨지는 소리 + 양손 강 0.5초 → 빨간 화면에 지은 대사와 이유 2초 → 현행범 엔딩 15초(결과 카드 없음)
//   엔딩이 끝나면 씬을 다시 불러 대기 화면으로(static은 각 Awake가 처음 값으로 돌림).
// 멈춤은 각 기능이 Shop.Phase == Result를 보고 한다(Shop이 그 프레임에 바꿈).
public class EndingPanel : MonoBehaviour
{
    public Transform anchor;            // 매대 너머 정면. 비우면 이 오브젝트 자리
    public ResultCard resultCard;
    public Font font;
    public int goalMoney = 3500;

    [Header("시간(초)")]
    public float cardSeconds = 8f;
    public float endingSeconds = 12f;
    public float redSeconds = 2f;
    public float caughtEndingSeconds = 15f;
    public float fadeSeconds = 1f;

    [Header("그림")]
    public Texture clearImage;          // Art/Ending/Ending_Clear.png
    public Texture shortfallImage;      // Art/Ending/Ending_Shortfall.png
    public Texture caughtImage;         // Art/Reuse/Story_Caught.png

    [Header("글자(설계서 p4. Jua에 없는 … · 는 쓰지 않는다)")]
    public string clearTitle = "본전 같은 소리";
    [TextArea] public string clearText = "잔금 송금 완료. 장부 인건비 칸은 '0원'.\n지은: \"두 달 고생했어.\"\n어느 쪽 고생인지는 묻지 못했다.";
    public string shortfallTitle = "잔금 펑크";
    [TextArea] public string shortfallText = "부동산에서 돈통 동전까지 셌다.\n마지막에 나온 건 '붕어빵 한 개 무료 쿠폰'.";
    public string caughtTitle = "현행범";
    [TextArea] public string caughtText = "지은: \"팥 하나, 그리고 해명 하나요.\"\n다음 날, 청첩장 PDF가 카톡으로 돌아왔다.";
    public string passByReason = "숨지 않았어요";      // 이 이유면 지나가기 대사, 나머지는 전화 대사
    public string passByLine = "자기...? 거기서 뭐 해?";
    public string phoneLine = "자기, 회사 아니지?";

    [Header("소리")]
    public AudioClip endBell;           // sfx_business_end_bell
    public AudioClip shatter;           // sfx_heart_shatter
    public AudioClip bgm;               // bgm_ending_bittersweet

    Transform panel, red;
    CanvasGroup panelGroup;
    Text title, body, redLine, redReason;
    RawImage picture;
    AudioSource sfx, music;

    // Shop.Awake가 OnEnded를 비우므로 Start에서 붙인다
    void Start()
    {
        Shop.OnEnded += OnEnded;
        sfx = gameObject.AddComponent<AudioSource>();
        music = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = music.playOnAwake = false;
        BuildPanel();
        BuildRed();
    }

    void OnDestroy()
    {
        Shop.OnEnded -= OnEnded;
    }

    void OnEnded(bool caught, string reason)
    {
        Debug.Log($"[Ending] 끝: caught={caught}, reason={reason}, money={Shop.Money}");
        StartCoroutine(caught ? CaughtFlow(reason) : TimeUpFlow());
    }

    IEnumerator TimeUpFlow()
    {
        Play(endBell);
        Buzz(0.3f, 0.1f);
        if (resultCard) resultCard.Show();
        yield return new WaitForSeconds(cardSeconds);
        if (resultCard) resultCard.Hide();
        bool clear = Shop.Money >= goalMoney;
        yield return ShowEnding(clear ? clearTitle : shortfallTitle, clear ? clearImage : shortfallImage, clear ? clearText : shortfallText, endingSeconds);
    }

    IEnumerator CaughtFlow(string reason)
    {
        Play(shatter);
        Buzz(1f, 0.5f);
        redLine.text = $"지은: \"{(reason == passByReason ? passByLine : phoneLine)}\"";
        redReason.text = string.IsNullOrEmpty(reason) ? "" : $"들킨 이유: {reason}";
        red.gameObject.SetActive(true);
        yield return new WaitForSeconds(redSeconds);
        red.gameObject.SetActive(false);
        yield return ShowEnding(caughtTitle, caughtImage, caughtText, caughtEndingSeconds);
    }

    IEnumerator ShowEnding(string name, Texture image, string text, float seconds)
    {
        title.text = name;
        picture.texture = image;
        picture.gameObject.SetActive(image);
        body.text = text;
        panel.gameObject.SetActive(true);
        if (bgm) { music.clip = bgm; music.Play(); }
        for (float t = 0; t < 0.5f; t += Time.deltaTime) { panelGroup.alpha = t / 0.5f; yield return null; }
        panelGroup.alpha = 1f;
        yield return new WaitForSeconds(seconds);
        if (ScreenFader.Instance) yield return ScreenFader.FadeOut(fadeSeconds);
        Reload();
    }

    static void Reload()
    {
        var scene = SceneManager.GetActiveScene();
        Debug.Log($"[Ending] 씬 다시 불러오기: {scene.name}");
        if (scene.buildIndex >= 0) { SceneManager.LoadScene(scene.buildIndex); return; }
#if UNITY_EDITOR
        // 빌드 목록에 없는 테스트 씬(에디터에서만)
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#endif
    }

    void Play(AudioClip clip)
    {
        if (clip) sfx.PlayOneShot(clip);
    }

    static void Buzz(float amplitude, float seconds)
    {
        foreach (var h in FindObjectsByType<HapticImpulsePlayer>(FindObjectsSortMode.None)) h.SendHapticImpulse(amplitude, seconds);
    }

    // ── 만들기 ──────────────────────────────────

    // 엔딩 패널: 어두운 배경에 엔딩 이름, 그림 1장(16:9), 글자 2~3줄
    void BuildPanel()
    {
        var canvas = EndingUI.MakeCanvas("EndingPanel", anchor ? anchor : transform, new Vector2(1500, 1150));
        panel = canvas.transform;
        panelGroup = panel.gameObject.AddComponent<CanvasGroup>();
        EndingUI.Box("Bg", panel, Vector2.zero, new Vector2(1500, 1150), EndingUI.Navy);
        title = EndingUI.Label("Title", panel, font, new Vector2(0, 470), new Vector2(1400, 130), 96, EndingUI.Orange);
        picture = EndingUI.New<RawImage>("Picture", panel, new Vector2(0, 130), new Vector2(960, 540));
        body = EndingUI.Label("Text", panel, font, new Vector2(0, -320), new Vector2(1400, 260), 54, EndingUI.Cream);
        panel.gameObject.SetActive(false);
    }

    // 빨간 화면: 카메라 앞 0.4m. 손·물건보다 위에 그리도록 ZTest Always(ScreenFader와 같은 방법)
    void BuildRed()
    {
        var cam = Camera.main.transform;
        var canvas = EndingUI.MakeCanvas("CaughtRed", cam, new Vector2(2400, 2400));
        canvas.sortingOrder = 100;
        red = canvas.transform;
        red.localPosition = new Vector3(0f, 0f, 0.4f);
        red.localRotation = Quaternion.identity;
        var mat = new Material(Shader.Find("UI/Default"));
        mat.SetInt("unity_GUIZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always);
        EndingUI.Box("Bg", red, Vector2.zero, new Vector2(2400, 2400), new Color(0.75f, 0.05f, 0.05f, 0.88f)).material = mat;
        redLine = EndingUI.Label("Line", red, font, new Vector2(0, 40), new Vector2(700, 80), 46, Color.white);
        redReason = EndingUI.Label("Reason", red, font, new Vector2(0, -40), new Vector2(700, 60), 32, EndingUI.Cream);
        redLine.material = redReason.material = mat;
        red.gameObject.SetActive(false);
    }
}
