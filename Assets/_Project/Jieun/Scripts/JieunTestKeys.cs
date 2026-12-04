using UnityEngine;
using UnityEngine.InputSystem;

// 테스트 씬 전용. 120초를 기다리지 않게 장사 시각을 건너뛴다. INT_Jieun 프리팹에는 넣지 않는다.
// 7 = 30초(지나가기 1번째), 8 = 55초(전화), 9 = 92초(지나가기 2번째). 각각 0.5초 앞으로 건너뛴다.
// C = 머리를 0.25m 낮추기/되돌리기(시뮬레이터에서 숨기 시험용, Camera Offset을 내림)
public class JieunTestKeys : MonoBehaviour
{
    public float businessSeconds = 120f;
    public Transform cameraOffset;
    public float crouchMeters = 0.25f;

    bool crouched;

    void Start()
    {
        Shop.Phase = ShopPhase.Business;
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        if (k.digit7Key.wasPressedThisFrame) JumpTo(30f);
        if (k.digit8Key.wasPressedThisFrame) JumpTo(55f);
        if (k.digit9Key.wasPressedThisFrame) JumpTo(92f);
        if (k.cKey.wasPressedThisFrame && cameraOffset)
        {
            crouched = !crouched;
            cameraOffset.localPosition += Vector3.up * (crouched ? -crouchMeters : crouchMeters);
            Debug.Log($"[JieunTest] crouch = {crouched}");
        }
    }

    public void JumpTo(float second)
    {
        Shop.Phase = ShopPhase.Business;
        Shop.TimeLeft = businessSeconds - (second - 0.5f);
        Debug.Log($"[JieunTest] 장사 {second - 0.5f}초로 건너뜀");
    }
}
