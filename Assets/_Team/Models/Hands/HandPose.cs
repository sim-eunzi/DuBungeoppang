using UnityEngine;
using UnityEngine.InputSystem;

// 컨트롤러 그립을 쥐면 쥔 손, 놓으면 편 손을 보여 준다.
public class HandPose : MonoBehaviour
{
    [Tooltip("XRI Left Interaction/Select Value 또는 XRI Right Interaction/Select Value")]
    public InputActionReference grip;
    public GameObject openHand;
    public GameObject grabHand;
    [Range(0f, 1f)] public float threshold = 0.5f;

    void Update()
    {
        bool grabbing = grip != null && grip.action.ReadValue<float>() > threshold;
        if (grabHand.activeSelf == grabbing) return;
        grabHand.SetActive(grabbing);
        openHand.SetActive(!grabbing);
    }
}
