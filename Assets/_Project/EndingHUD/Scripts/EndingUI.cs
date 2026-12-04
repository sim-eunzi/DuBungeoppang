using UnityEngine;
using UnityEngine.UI;

// 타이머·결과 카드·엔딩 패널이 같이 쓰는 World Space Canvas 만들기 도우미.
// 1px = 1mm(Canvas 크기 1000 = 1m). 글자는 Jua(없는 글자: … · × ✓ ← 등은 쓰지 않는다).
public static class EndingUI
{
    // 설계서 화풍 색: 남색, 주황, 크림, 갈색, 하늘색
    public static readonly Color Navy = new Color32(0x1E, 0x22, 0x35, 0xF2);
    public static readonly Color Orange = new Color32(0xE8, 0xA3, 0x3D, 0xFF);
    public static readonly Color Cream = new Color32(0xFB, 0xF3, 0xE4, 0xFF);
    public static readonly Color Brown = new Color32(0x8A, 0x45, 0x17, 0xFF);
    public static readonly Color Sky = new Color32(0x8F, 0xB0, 0xE0, 0xFF);
    public static readonly Color Gold = new Color32(0xFF, 0xC4, 0x2E, 0xFF);
    public static readonly Color Red = new Color32(0xE5, 0x3A, 0x3A, 0xFF);

    static Sprite disc, white;

    // 흰 사각형(Filled 막대용. Filled는 스프라이트가 있어야 한다)
    public static Sprite White => white ? white : white = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));

    // 둥근 원(가장자리 부드럽게). 원형 타이머의 판·링, 도장에 쓴다
    public static Sprite Disc
    {
        get
        {
            if (disc) return disc;
            const int n = 256;
            var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
            float c = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(c - d)));
            }
            tex.Apply();
            return disc = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
        }
    }

    public static Canvas MakeCanvas(string name, Transform parent, Vector2 sizeMm)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = sizeMm;
        rt.localScale = Vector3.one * 0.001f;
        return canvas;
    }

    public static Image Box(string name, Transform parent, Vector2 pos, Vector2 size, Color color, Sprite sprite = null)
    {
        var img = New<Image>(name, parent, pos, size);
        img.sprite = sprite;
        img.color = color;
        return img;
    }

    public static Text Label(string name, Transform parent, Font font, Vector2 pos, Vector2 size, int fontSize, Color color, TextAnchor align = TextAnchor.MiddleCenter)
    {
        var t = New<Text>(name, parent, pos, size);
        t.font = font;
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = align;
        t.lineSpacing = 1.1f;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.supportRichText = true;
        return t;
    }

    public static T New<T>(string name, Transform parent, Vector2 pos, Vector2 size) where T : Graphic
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var g = go.AddComponent<T>();
        g.raycastTarget = false;
        return g;
    }

    // 1250 → "1,250만"
    public static string Man(int amount) => amount.ToString("N0", System.Globalization.CultureInfo.InvariantCulture) + "만";
}
