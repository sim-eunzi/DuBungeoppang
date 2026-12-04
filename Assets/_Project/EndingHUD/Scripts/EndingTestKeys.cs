using UnityEngine;
using UnityEngine.InputSystem;

// 테스트 씬 전용(Test_Ending). 판매·지은 없이 결과 카드·엔딩을 시험한다. INT_ 프리팹에는 넣지 않는다.
// 시작하면 장사(Business).
//   1 = 완벽 판매(+완벽 값, 콤보+1)   2 = 덜 익음 판매(+200만, 콤보 끊김, 탄 것 +1)   3 = 놓친 손님 +1
//   0 = 목표(3,500만)까지 채우기       4 = D-11(남은 22초)로 건너뛰기             5 = 시간 끝(남은 0.5초)
//   6 = 들킴: 지나가기("숨지 않았어요") 7 = 들킴: 전화("전화를 안 받았어요")
public class EndingTestKeys : MonoBehaviour
{
    public int goalMoney = 3500;
    public int rawPrice = 200;

    void Start()
    {
        Shop.Phase = ShopPhase.Business;
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        if (k.digit1Key.wasPressedThisFrame) { Shop.SoldPerfect++; Mold.Combo++; Shop.AddMoney(Shop.PerfectPrice, Vector3.zero); Log("완벽 판매"); }
        if (k.digit2Key.wasPressedThisFrame) { Shop.SoldRaw++; Mold.Combo = 0; Mold.BurntCount++; Shop.AddMoney(rawPrice, Vector3.zero); Log("덜 익음 + 탄 것"); }
        if (k.digit3Key.wasPressedThisFrame) { Shop.Missed++; Log("놓친 손님"); }
        if (k.digit0Key.wasPressedThisFrame) { Shop.AddMoney(Mathf.Max(0, goalMoney - Shop.Money), Vector3.zero); Log("목표까지 채움"); }
        if (k.digit4Key.wasPressedThisFrame) { Shop.TimeLeft = 22f; Log("남은 22초"); }
        if (k.digit5Key.wasPressedThisFrame) { Shop.TimeLeft = 0.5f; Log("시간 끝"); }
        if (k.digit6Key.wasPressedThisFrame) Shop.Caught("숨지 않았어요");
        if (k.digit7Key.wasPressedThisFrame) Shop.Caught("전화를 안 받았어요");
    }

    static void Log(string what) =>
        Debug.Log($"[EndingTest] {what}: 돈 {Shop.Money}, 완벽 {Shop.SoldPerfect}, 덜 익음 {Shop.SoldRaw}, 탄 {Mold.BurntCount}, 콤보 {Mold.Combo}, 놓침 {Shop.Missed}, 남은 {Shop.TimeLeft:F1}초");
}
