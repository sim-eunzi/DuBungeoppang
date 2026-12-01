using UnityEngine;

// 붕어빵 틀. 뼈대만 있다. 내용은 F1(굽기)에서 채운다.
// static 값은 굽기가 쓰고 결과 카드가 읽는다(DEV_PLAN.md "같이 쓰는 값").
public class Mold : MonoBehaviour
{
    public const int TraySize = 12;

    public static int Combo;       // 완벽이 이어진 횟수
    public static int BurntCount;  // 태운 수
    public static Fish[] Tray = new Fish[TraySize];  // 쟁반 12칸. 빈 칸은 null

    void Awake()
    {
        // 씬을 다시 불러도 static이 남지 않게 처음 값으로 돌린다(틀이 2개라 두 번 불려도 같다).
        Combo = 0;
        BurntCount = 0;
        Tray = new Fish[TraySize];
    }
}
