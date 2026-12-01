using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// 팥 주걱(늘 팥이 묻어 있음). 끝(tip)이 붓는 점에 닿는지는 MoldStation이 본다.
// 반죽 뒤 5초 동안 팥을 안 넣은 틀이 있으면 깜빡여 안내한다. 벌칙은 없다(설계서 p9).
[RequireComponent(typeof(XRGrabInteractable))]
public class BeanScoop : MonoBehaviour
{
    public Transform tip;
    public Renderer glowRenderer;
    public Color glowColor = new Color(1f, 0.9f, 0.2f);

    public XRGrabInteractable Grab { get; private set; }
    MoldStation[] molds;
    Color baseColor;

    void Awake()
    {
        Grab = GetComponent<XRGrabInteractable>();
        baseColor = glowRenderer.material.color;
    }

    void Start()
    {
        molds = FindObjectsByType<MoldStation>(FindObjectsSortMode.None);
    }

    void Update()
    {
        bool hint = false;
        foreach (var m in molds) hint |= m.WantsBeanHint;
        bool on = hint && Mathf.Repeat(Time.time, 0.6f) < 0.4f;
        glowRenderer.material.color = on ? glowColor : baseColor;
    }
}
