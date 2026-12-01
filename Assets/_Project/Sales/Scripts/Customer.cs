using UnityEngine;

// 손님 자리 하나(CustomerSpot_L/R)에 붙인다. 등장·주문·기다림·결제·떠남을 이 자리에서 처리한다(설계서 p14~16).
// 손님은 걷지 않고 이 자리에서 나타났다 사라진다.
public class Customer : MonoBehaviour
{
    public bool isLeft;       // 두 자리에 동시에 오면 왼쪽 먼저 주문을 받는다
    public Transform model;   // 손님 모습. 자리의 자식
    public Transform bagSpot; // 이 손님의 봉투 자리(Spot_Bag_L/R)
}
