using Unity.XR.CoreUtils;
using UnityEngine;

// 키 측정(설계서 p6, p26). Begin() ~ Stop() 동안 매 프레임 카메라 높이(XR Origin 기준)의 최댓값을 잰다.
// 허리를 굽힌 순간이 섞여도 최댓값이라 기준이 낮아지지 않는다.
public class HeightCalibration : MonoBehaviour
{
    public XROrigin xrOrigin;
    [Tooltip("허용 범위(m). 밖이면 다시 잰다")]
    public float minEye = 1.0f;
    public float maxEye = 2.0f;

    public float Max { get; private set; }
    public bool InRange => Max >= minEye && Max <= maxEye;
    bool measuring;

    public void Begin() { Max = 0f; measuring = true; }
    public void Stop() { measuring = false; }

    void Update()
    {
        if (measuring) Max = Mathf.Max(Max, xrOrigin.CameraInOriginSpaceHeight);
    }
}
