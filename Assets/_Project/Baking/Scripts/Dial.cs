using UnityEngine;

// 틀 위 다이얼. 바늘이 15초에 한 바퀴(맨 위에서 시계 방향). 흰 0~6초, 초록 6~10초, 빨강 10~15초(설계서 p10, p22).
// 판은 Quad, 색 구간은 시작할 때 텍스처로 그린다(동그라미 밖은 투명, 재질은 Alpha Clip). Quad 앞면(-Z 쪽)이 사람을 보게 둔다.
public class Dial : MonoBehaviour
{
    public Transform needlePivot;   // 로컬 Z축으로 돈다. 바늘은 처음에 +Y(맨 위)를 가리킨다
    public Renderer face;
    public float lapSeconds = 15f;
    public float greenFrom = 6f;
    public float redFrom = 10f;
    public Color white = new Color(0.95f, 0.95f, 0.95f);
    public Color green = new Color(0.2f, 0.8f, 0.3f);
    public Color red = new Color(0.85f, 0.15f, 0.1f);
    public Color rim = new Color(0.15f, 0.15f, 0.15f);

    void Start()
    {
        face.material.mainTexture = MakeTexture(64);
        Show(0f);
    }

    public void Show(float seconds)
    {
        needlePivot.localRotation = Quaternion.Euler(0f, 0f, -360f * Mathf.Clamp01(seconds / lapSeconds));
    }

    Texture2D MakeTexture(int size)
    {
        var tex = new Texture2D(size, size) { wrapMode = TextureWrapMode.Clamp };
        float c = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = x - c, dy = y - c;
            float d2 = dx * dx + dy * dy;
            Color col = d2 <= c * c ? rim : Color.clear;  // 동그란 판, 바깥은 투명
            if (d2 <= c * c * 0.8f)
            {
                float deg = Mathf.Repeat(Mathf.Atan2(dx, dy) * Mathf.Rad2Deg, 360f);  // 맨 위 0°, 시계 방향
                float sec = deg / 360f * lapSeconds;
                col = sec < greenFrom ? white : sec < redFrom ? green : red;
            }
            tex.SetPixel(x, y, col);
        }
        tex.Apply();
        return tex;
    }
}
