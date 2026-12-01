using UnityEngine;
using UnityEngine.InputSystem;

// 테스트 씬 전용. 프롤로그 없이 판매를 시험하려고 Shop.Phase를 직접 바꾼다. INT_Sales 프리팹에는 넣지 않는다.
// 키보드 1 = 연습(Tutorial), 2 = 장사(Business), 3 = 끝(Result), 4 = 지은 이벤트 켜기/끄기(Shop.EventActive)
public class SalesTestPhase : MonoBehaviour
{
    public ShopPhase startPhase = ShopPhase.Business;

    void Start()
    {
        Set(startPhase);
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        if (k.digit1Key.wasPressedThisFrame) Set(ShopPhase.Tutorial);
        if (k.digit2Key.wasPressedThisFrame) Set(ShopPhase.Business);
        if (k.digit3Key.wasPressedThisFrame) Set(ShopPhase.Result);
        if (k.digit4Key.wasPressedThisFrame)
        {
            Shop.EventActive = !Shop.EventActive;
            Debug.Log($"[SalesTest] Shop.EventActive = {Shop.EventActive}");
        }
    }

    void Set(ShopPhase phase)
    {
        Shop.Phase = phase;
        Debug.Log($"[SalesTest] Shop.Phase = {phase}");
    }
}
