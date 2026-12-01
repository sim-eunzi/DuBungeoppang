using UnityEngine;

// 손님 머리 위 말풍선(설계서 p15). 붕어빵 그림 n개 + "×n", 둘레 링(남은 시간), 봉투 숫자 "봉투 0/n".
// 재촉(p29): 1단계 노란 링·땀방울, 2단계 빨간 링·느낌표·"빨리요!". Say는 주문 대신 한마디("흥!" 등)를 띄운다.
// 결제 때 원 위에 "+900만"이 1초 떠오르고, 원 안은 반응(하트 "와!" / 시무룩 "덜 익었네…")으로 바뀐다.
// 지은 이벤트 중에는 주문 대신 "…"(봉투 숫자는 그대로).
// 시작할 때 자식들을 코드로 만든다. 늘 사람(카메라) 쪽으로 돌아선다(좌우로만).
public class OrderBubble : MonoBehaviour
{
    public Font font;
    public Texture2D fishIcon;      // 팀 아이콘(텍스처). 실행 중에 Sprite로 만든다
    public Texture2D sweatIcon;
    public Texture2D exclamationIcon;
    public Texture2D heartIcon;
    public Texture2D sadIcon;
    public float radius = 0.2f;     // 링 반지름(m)
    public float iconSize = 0.1f;
    public int maxIcons = 3;
    public Color panel = new Color(1f, 1f, 1f, 0.92f);
    public Color ringColor = new Color(0.2f, 0.8f, 0.3f);
    public Color hurryColor = new Color(1f, 0.8f, 0.1f);
    public Color urgentColor = new Color(0.9f, 0.15f, 0.1f);
    public Color moneyColor = new Color(1f, 0.75f, 0.1f);
    public float moneySeconds = 1f;
    public float moneyRise = 0.1f;
    public Color textColor = new Color(0.2f, 0.12f, 0.05f);

    SpriteRenderer[] icons;
    TextMesh countText;
    TextMesh bagText;
    LineRenderer ring;
    SpriteRenderer sweat;
    SpriteRenderer exclamation;
    TextMesh hurryText;
    TextMesh sayText;
    SpriteRenderer heart;
    SpriteRenderer sad;
    TextMesh moneyText;
    float moneyFor = -1f;
    int order;
    int urgency;
    bool paused;
    bool built;

    // 숨기기는 Customer가 한다(꺼진 채 시작하면 Awake가 Show 뒤에 불리기 때문)
    void Awake()
    {
        Build();
    }

    public void Show(int count)
    {
        Build();
        order = count;
        paused = false;
        for (int i = 0; i < icons.Length; i++) icons[i].gameObject.SetActive(i < count);
        float left = -(Mathf.Min(count, maxIcons) - 1) * iconSize * 0.55f;
        for (int i = 0; i < icons.Length; i++)
            icons[i].transform.localPosition = new Vector3(left + i * iconSize * 1.1f, 0.075f, 0f);
        countText.text = "×" + count;
        SetBagCount(0);
        SetTimeLeft(1f);
        SetUrgency(0);
        SetOrderVisible(true);
        moneyText.gameObject.SetActive(false);
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Say(string text, Color color)
    {
        SetOrderVisible(false);
        SetUrgency(0);
        sayText.text = text;
        sayText.color = color;
        sayText.characterSize = text.Length > 3 ? 0.012f : 0.022f; // 긴 말은 원 안에 들어가게
        sayText.transform.localPosition = new Vector3(0f, 0f, -0.005f);
        gameObject.SetActive(true);
    }

    // 결제 반응. 그림을 위에, 말을 아래에
    public void React(bool happy, string text, Color color)
    {
        Say(text, color);
        sayText.transform.localPosition = new Vector3(0f, -0.055f, -0.005f);
        heart.gameObject.SetActive(happy);
        sad.gameObject.SetActive(!happy);
    }

    // amount: 만 원
    public void ShowMoney(int amount)
    {
        SetUrgency(0);
        moneyText.text = "+" + amount.ToString("N0") + "만";
        moneyText.gameObject.SetActive(true);
        moneyFor = 0f;
    }

    void Update()
    {
        if (moneyFor < 0f) return;
        moneyFor += Time.deltaTime;
        moneyText.transform.localPosition = new Vector3(0f, radius + 0.08f + moneyRise * moneyFor / moneySeconds, -0.005f);
        if (moneyFor >= moneySeconds)
        {
            moneyText.gameObject.SetActive(false);
            moneyFor = -1f;
        }
    }

    void SetOrderVisible(bool on)
    {
        foreach (var icon in icons) if (!on) icon.gameObject.SetActive(false);
        countText.gameObject.SetActive(on);
        bagText.gameObject.SetActive(on);
        ring.gameObject.SetActive(on);
        sayText.gameObject.SetActive(!on);
        heart.gameObject.SetActive(false);
        sad.gameObject.SetActive(false);
    }

    public void SetBagCount(int n)
    {
        bagText.text = "봉투 " + n + "/" + order;
    }

    // fraction: 남은 시간 비율 1→0. 링이 맨 위에서 시계 방향으로 줄어든다
    public void SetTimeLeft(float fraction)
    {
        fraction = Mathf.Clamp01(fraction);
        int n = ring.positionCount;
        for (int i = 0; i < n; i++)
        {
            float a = fraction * 2f * Mathf.PI * i / (n - 1);
            ring.SetPosition(i, new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0f) * radius);
        }
    }

    // 0 보통, 1 남은 15초, 2 남은 7초
    public void SetUrgency(int level)
    {
        urgency = level;
        Color c = level == 2 ? urgentColor : level == 1 ? hurryColor : ringColor;
        ring.startColor = c;
        ring.endColor = c;
        sweat.gameObject.SetActive(!paused && level == 1);
        exclamation.gameObject.SetActive(!paused && level == 2);
        hurryText.text = "빨리요!";
        hurryText.color = urgentColor;
        hurryText.gameObject.SetActive(!paused && level == 2);
    }

    // 원 위의 한 줄(연습 손님 "사장님, 2개요!"). 재촉이 바뀌면 사라진다
    public void Headline(string text)
    {
        hurryText.text = text;
        hurryText.color = Color.white; // 원 밖(밤하늘)이라 흰 글자(p28)
        hurryText.gameObject.SetActive(true);
    }

    // 지은 이벤트 중: 주문 그림·링·재촉 표시를 숨기고 "…". 봉투 숫자는 두어서 담기·결제가 보인다
    public void SetPaused(bool on)
    {
        paused = on;
        for (int i = 0; i < icons.Length; i++) icons[i].gameObject.SetActive(!on && i < order);
        countText.gameObject.SetActive(!on);
        ring.gameObject.SetActive(!on);
        sayText.gameObject.SetActive(on);
        if (on)
        {
            sayText.text = "…";
            sayText.color = textColor;
            sayText.characterSize = 0.035f; // "…"는 글자 하나라 작아 보여서 크게
            sayText.transform.localPosition = new Vector3(0f, 0.05f, -0.005f);
        }
        SetUrgency(urgency);
    }

    void LateUpdate()
    {
        var cam = Camera.main;
        if (cam == null) return;
        Vector3 away = transform.position - cam.transform.position;
        away.y = 0f;
        if (away.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(away);
    }

    void Build()
    {
        if (built) return;
        built = true;

        var bg = new GameObject("Panel").AddComponent<SpriteRenderer>();
        bg.transform.SetParent(transform, false);
        bg.transform.localPosition = new Vector3(0f, 0f, 0.01f);
        bg.sprite = Disc(64);
        bg.color = panel;
        bg.sortingOrder = -1; // 투명끼리는 거리로 순서가 바뀌므로 판은 늘 뒤, 그림·링·글자는 앞
        bg.transform.localScale = Vector3.one * radius * 2f;

        var fish = MakeSprite(fishIcon, iconSize);
        icons = new SpriteRenderer[maxIcons];
        for (int i = 0; i < maxIcons; i++)
        {
            icons[i] = new GameObject("Fish" + i).AddComponent<SpriteRenderer>();
            icons[i].transform.SetParent(transform, false);
            icons[i].sprite = fish;
            icons[i].sortingOrder = 1;
        }

        // 글자 높이: 1.5m 거리라 6cm 이상(설계서 p27 "1m마다 4cm")
        countText = MakeText("Count", new Vector3(0f, -0.01f, -0.005f), 0.016f);
        bagText = MakeText("Bag", new Vector3(0f, -0.105f, -0.005f), 0.013f);
        hurryText = MakeText("Hurry", new Vector3(0f, radius + 0.08f, -0.005f), 0.016f);
        hurryText.text = "빨리요!";
        hurryText.color = urgentColor;
        sayText = MakeText("Say", new Vector3(0f, 0f, -0.005f), 0.022f);
        moneyText = MakeText("Money", new Vector3(0f, radius + 0.08f, -0.005f), 0.02f);
        moneyText.color = moneyColor;
        moneyText.gameObject.SetActive(false);

        sweat = MakeIcon("Sweat", sweatIcon, new Vector3(radius * 0.85f, radius * 0.85f, -0.005f));
        exclamation = MakeIcon("Exclamation", exclamationIcon, new Vector3(radius * 0.85f, radius * 0.85f, -0.005f));
        heart = MakeIcon("Heart", heartIcon, new Vector3(0f, 0.06f, -0.005f));
        sad = MakeIcon("Sad", sadIcon, new Vector3(0f, 0.06f, -0.005f));

        ring = new GameObject("Ring").AddComponent<LineRenderer>();
        ring.transform.SetParent(transform, false);
        ring.useWorldSpace = false;
        ring.positionCount = 49;
        ring.widthMultiplier = 0.02f;
        ring.material = new Material(Shader.Find("Sprites/Default"));
        ring.sortingOrder = 1;
    }

    SpriteRenderer MakeIcon(string name, Texture2D tex, Vector3 pos)
    {
        var sr = new GameObject(name).AddComponent<SpriteRenderer>();
        sr.transform.SetParent(transform, false);
        sr.transform.localPosition = pos;
        sr.sprite = MakeSprite(tex, iconSize);
        sr.sortingOrder = 2;
        sr.gameObject.SetActive(false);
        return sr;
    }

    static Sprite MakeSprite(Texture2D tex, float meters)
    {
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width / meters);
    }

    TextMesh MakeText(string name, Vector3 pos, float size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = pos;
        var tm = go.AddComponent<TextMesh>();
        tm.font = font;
        var mr = go.GetComponent<MeshRenderer>();
        mr.sharedMaterial = font.material;
        mr.sortingOrder = 2;
        tm.fontSize = 64;
        tm.characterSize = size;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = textColor;
        return tm;
    }

    // 지름 1m 흰 원
    static Sprite Disc(int size)
    {
        var tex = new Texture2D(size, size) { wrapMode = TextureWrapMode.Clamp };
        float c = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
            tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01((1f - d) * c)));
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
