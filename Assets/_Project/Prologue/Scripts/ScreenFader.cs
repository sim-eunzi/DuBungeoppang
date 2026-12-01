using System.Collections;
using UnityEngine;

// 메인 카메라 앞 검은 판 1개(설계서 p5). 다른 기능은 이것만 부른다:
//   yield return ScreenFader.FadeOut(1f);   // 화면이 검어짐
//   yield return ScreenFader.FadeIn(1f);    // 다시 밝아짐
//   ScreenFader.SetColor(Color.red);        // 빨간 화면 등 색만 바꿈(알파는 Fade가 정함)
// 씬에 이 컴포넌트가 하나 있어야 한다(INT_Prologue 안에 있음).
public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;

    [Tooltip("카메라 앞 거리(m). Near Clip(0.01)보다 멀게")]
    public float distance = 0.05f;
    public Color color = Color.black;

    Material mat;
    GameObject quad;
    float alpha;

    void Awake()
    {
        Instance = this;
        var cam = Camera.main.transform;
        quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "ScreenFader_Quad";
        Destroy(quad.GetComponent<Collider>());
        quad.transform.SetParent(cam, false);
        quad.transform.localPosition = new Vector3(0, 0, distance);
        quad.transform.localScale = Vector3.one * distance * 10f; // 시야를 넉넉히 덮음
        // UI/Default는 빌드에 항상 들어 있고, ZTest를 Always로 바꿔 손·물건 위에도 덮을 수 있다.
        mat = new Material(Shader.Find("UI/Default"));
        mat.SetInt("unity_GUIZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always);
        mat.renderQueue = 5000;
        quad.GetComponent<MeshRenderer>().sharedMaterial = mat;
        Apply();
    }

    public static IEnumerator FadeOut(float seconds = 1f) => Instance.Fade(1f, seconds);
    public static IEnumerator FadeIn(float seconds = 1f) => Instance.Fade(0f, seconds);
    public static void SetColor(Color c) { Instance.color = c; Instance.Apply(); }
    public static bool IsBlack => Instance.alpha >= 1f;

    IEnumerator Fade(float to, float seconds)
    {
        float from = alpha;
        for (float t = 0; t < seconds; t += Time.deltaTime)
        {
            alpha = Mathf.Lerp(from, to, t / seconds);
            Apply();
            yield return null;
        }
        alpha = to;
        Apply();
    }

    void Apply()
    {
        var c = color; c.a = alpha;
        mat.color = c;
        quad.SetActive(alpha > 0f);
    }
}
