using UnityEngine;

public enum BakeState { Raw, Perfect, Burnt }

// 붕어빵 하나. 프리팹에 태그 "Fish"와 함께 붙인다.
// state는 굽기가 뒤집는 순간 한 번 정하고, 판매가 읽는다(DEV_PLAN.md "같이 쓰는 값").
public class Fish : MonoBehaviour
{
    public BakeState state = BakeState.Raw;
}
