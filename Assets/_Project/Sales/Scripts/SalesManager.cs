using System;
using UnityEngine;

// 주문 목록과 손님 자리들을 묶는다. 주문은 목록을 차례로, 끝나면 처음부터(무작위 없음, 설계서 p15).
// 두 자리에 같은 프레임에 손님이 오면 왼쪽 먼저 주문을 받는다.
public class SalesManager : MonoBehaviour
{
    public int[] orders = { 2, 1, 3, 2, 2, 1, 3, 2 };
    public Customer[] customers;

    void Awake()
    {
        Array.Sort(customers, (a, b) => b.isLeft.CompareTo(a.isLeft));
    }

    // 손님의 기다림이 Update에서 끝난 뒤 같은 프레임에 왼쪽부터 주문을 나눠 준다.
    void LateUpdate()
    {
        if (Shop.Phase != ShopPhase.Business) return;
        foreach (var c in customers)
            if (c.ReadyToArrive) c.Arrive(NextOrder());
    }

    int NextOrder()
    {
        int count = orders[Shop.OrderIndex % orders.Length];
        Shop.OrderIndex++;
        return count;
    }
}
