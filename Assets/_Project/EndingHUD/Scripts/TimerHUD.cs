using UnityEngine;
using UnityEngine.UI;

// F7 기둥의 원형 타이머(잔금일 D-) + 모은 돈 카운터. Shop.TimeLeft, Shop.Money를 읽기만 한다.
// 머리를 따라다니지 않고 timerAnchor·moneyAnchor 자리에 고정(설계서 p27·p29~30).
//   연습(Tutorial): "준비" / 장사(Business): D-60 → D-0, 2초에 하루 / D-10부터 빨강 + 째깍 소리(끝까지)
//   모은 돈 "1,250만 / 3,500만"과 막대. 돈이 바뀌면 숫자가 톡 튄다. 목표를 넘는 순간 금색 + "잔금 OK" 도장 1번
public class TimerHUD : MonoBehaviour
{
    public Transform timerAnchor;
    public Transform moneyAnchor;
    public Font font;

    [Header("숫자")]
    public float businessSeconds = 120f;
    public int startDays = 60;          // D-60
    public int warnDays = 10;           // D-10(남은 20초)부터 빨강·째깍
    public int goalMoney = 3500;        // 만 원

    [Header("소리")]
    public AudioClip tick;              // loop_clock_tick
    public AudioClip stamp;             // sfx_stamp_thump

    Image ring, bar, stampMark;
    Text dayText, dayLabel, moneyText;
    AudioSource tickSource, sfx;
    int shownMoney = -1;
    float moneyChangedAt = -10f, stampedAt = -10f;
    bool stamped;

    void Start()
    {
        BuildTimer();
        BuildMoney();
        tickSource = gameObject.AddComponent<AudioSource>();
        tickSource.clip = tick;
        tickSource.loop = true;
        tickSource.playOnAwake = false;
        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
    }

    void Update()
    {
        UpdateTimer();
        UpdateMoney();
    }

    // 남은 날: 120초 = D-60, 2초에 하루. 0초 = D-0
    int DaysLeft => Mathf.Clamp(Mathf.CeilToInt(Shop.TimeLeft / businessSeconds * startDays), 0, startDays);

    void UpdateTimer()
    {
        bool business = Shop.Phase == ShopPhase.Business;
        bool before = Shop.Phase == ShopPhase.Intro || Shop.Phase == ShopPhase.Tutorial;
        int days = before ? startDays : DaysLeft;
        bool warn = !before && days <= warnDays;
        Color c = warn ? EndingUI.Red : EndingUI.Orange;

        ring.fillAmount = before ? 1f : Mathf.Clamp01(Shop.TimeLeft / businessSeconds);
        ring.color = c;
        dayText.text = Shop.Phase == ShopPhase.Tutorial ? "준비" : "D-" + days;
        dayText.color = warn ? EndingUI.Red : EndingUI.Cream;
        // 빨강일 때는 1초에 한 번 살짝 커졌다 작아진다
        float pulse = warn && business ? 1f + 0.08f * Mathf.Abs(Mathf.Sin(Time.time * Mathf.PI)) : 1f;
        dayText.transform.localScale = Vector3.one * pulse;

        bool shouldTick = business && warn;
        if (shouldTick && !tickSource.isPlaying && tick) tickSource.Play();
        if (!shouldTick && tickSource.isPlaying) tickSource.Stop();
    }

    void UpdateMoney()
    {
        int money = Shop.Money;
        if (money != shownMoney)
        {
            if (shownMoney >= 0) moneyChangedAt = Time.time;
            shownMoney = money;
            bool reached = money >= goalMoney;
            moneyText.text = $"{EndingUI.Man(money)} / {EndingUI.Man(goalMoney)}";
            moneyText.color = reached ? EndingUI.Gold : EndingUI.Cream;
            bar.fillAmount = Mathf.Clamp01((float)money / goalMoney);
            bar.color = reached ? EndingUI.Gold : EndingUI.Sky;
            if (reached && !stamped)
            {
                stamped = true;
                stampedAt = Time.time;
                stampMark.gameObject.SetActive(true);
                if (stamp) sfx.PlayOneShot(stamp);
            }
        }
        moneyText.transform.localScale = Vector3.one * (1f + 0.25f * Mathf.Clamp01(1f - (Time.time - moneyChangedAt) * 4f));
        // 도장: 크게 나타났다가 0.2초 만에 쾅 찍힌다
        if (stamped) stampMark.transform.localScale = Vector3.one * Mathf.Lerp(1.8f, 1f, Mathf.Clamp01((Time.time - stampedAt) * 5f));
    }

    // ── 만들기 ──────────────────────────────────

    void BuildTimer()
    {
        var root = EndingUI.MakeCanvas("TimerCanvas", timerAnchor ? timerAnchor : transform, new Vector2(220, 260)).transform;
        EndingUI.Box("Disc", root, new Vector2(0, -20), new Vector2(220, 220), EndingUI.Navy, EndingUI.Disc);
        ring = EndingUI.Box("Ring", root, new Vector2(0, -20), new Vector2(200, 200), EndingUI.Orange, EndingUI.Disc);
        ring.type = Image.Type.Filled;
        ring.fillMethod = Image.FillMethod.Radial360;
        ring.fillOrigin = (int)Image.Origin360.Top;
        ring.fillClockwise = false;     // 12시에서 시계 방향으로 줄어든다
        EndingUI.Box("Hole", root, new Vector2(0, -20), new Vector2(160, 160), EndingUI.Navy, EndingUI.Disc);
        dayLabel = EndingUI.Label("Label", root, font, new Vector2(0, 112), new Vector2(240, 40), 30, EndingUI.Cream);
        dayLabel.text = "잔금일까지";
        dayText = EndingUI.Label("Days", root, font, new Vector2(0, -20), new Vector2(160, 80), 54, EndingUI.Cream);
    }

    void BuildMoney()
    {
        var root = EndingUI.MakeCanvas("MoneyCanvas", moneyAnchor ? moneyAnchor : transform, new Vector2(320, 150)).transform;
        EndingUI.Box("Bg", root, Vector2.zero, new Vector2(320, 150), EndingUI.Navy);
        var label = EndingUI.Label("Label", root, font, new Vector2(0, 48), new Vector2(300, 40), 28, EndingUI.Sky);
        label.text = "모은 돈";
        moneyText = EndingUI.Label("Money", root, font, new Vector2(0, 2), new Vector2(320, 50), 38, EndingUI.Cream);
        EndingUI.Box("BarBg", root, new Vector2(0, -48), new Vector2(280, 22), new Color(1f, 1f, 1f, 0.15f));
        bar = EndingUI.Box("Bar", root, new Vector2(0, -48), new Vector2(280, 22), EndingUI.Sky);
        bar.sprite = EndingUI.White;
        bar.type = Image.Type.Filled;
        bar.fillMethod = Image.FillMethod.Horizontal;
        stampMark = EndingUI.Box("Stamp", root, new Vector2(118, 50), new Vector2(110, 110), new Color(0.9f, 0.2f, 0.2f, 0.9f), EndingUI.Disc);
        var ok = EndingUI.Label("Text", stampMark.transform, font, Vector2.zero, new Vector2(110, 110), 30, Color.white);
        ok.text = "잔금\nOK";
        stampMark.transform.localRotation = Quaternion.Euler(0, 0, 15f);
        stampMark.gameObject.SetActive(false);
    }
}
