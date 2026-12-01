using System;
using System.Collections;
using UnityEngine;

// 주문 목록과 손님 자리들을 묶는다. 주문은 목록을 차례로, 끝나면 처음부터(무작위 없음, 설계서 p15).
// 두 자리에 같은 프레임에 손님이 오면 왼쪽 먼저 주문을 받는다.
// 연습(Tutorial): 왼쪽 1곳에 연습 손님 한 번(2마리, 재촉 없음). 첫 판매 또는 60초에 장사(Business) 시작.
// 장사 끝(Shop.OnEnded): 기다리던 손님은 멈췄다가 결과 카드와 함께 사라진다(놓친 손님 아님).
public class SalesManager : MonoBehaviour
{
    public int[] orders = { 2, 1, 3, 2, 2, 1, 3, 2 };
    public Customer[] customers;
    public int practiceOrder = 2;
    public float practiceSeconds = 60f;
    public float hideAfterEnd = 0f; // 장사 끝에서 손님이 사라지기까지. 결과 카드(F6)가 뜨는 때에 맞춘다

    ShopPhase lastPhase;
    float practiceFor;
    bool practiceCame;

    void Awake()
    {
        Array.Sort(customers, (a, b) => b.isLeft.CompareTo(a.isLeft));
        lastPhase = Shop.Phase;
    }

    // Shop.Awake가 OnEnded를 비우므로 Start에서 붙인다
    void Start()
    {
        Shop.OnEnded += OnShopEnded;
    }

    void OnShopEnded(bool caught, string reason)
    {
        foreach (var c in customers) c.Freeze();
        StartCoroutine(HideCustomers());
    }

    IEnumerator HideCustomers()
    {
        if (hideAfterEnd > 0f) yield return new WaitForSeconds(hideAfterEnd);
        foreach (var c in customers) c.Hide();
    }

    // 손님의 기다림이 Update에서 끝난 뒤 같은 프레임에 왼쪽부터 주문을 나눠 준다.
    void LateUpdate()
    {
        if (Shop.Phase == ShopPhase.Tutorial) Practice();

        // 연습이 이 프레임에 장사로 바꾼 경우도 손님을 들이기 전에 잡는다
        if (Shop.Phase != lastPhase)
        {
            if (Shop.Phase == ShopPhase.Business)
                foreach (var c in customers) c.RestartArriveDelay(); // 장사 시작 때 두 자리 모두 3초 뒤
            lastPhase = Shop.Phase;
        }

        if (Shop.Phase != ShopPhase.Business) return;
        foreach (var c in customers)
            if (c.ReadyToArrive) c.Arrive(NextOrder());
    }

    void Practice()
    {
        var left = customers[0];
        practiceFor += Time.deltaTime;
        if (!practiceCame && left.ReadyToArrive)
        {
            left.Arrive(practiceOrder, true);
            practiceCame = true;
        }

        if (left.Paid)
        {
            Shop.Phase = ShopPhase.Business;
        }
        else if (practiceFor >= practiceSeconds)
        {
            if (left.IsPresent && !left.IsLeaving) left.LeaveWithoutBuying("다음에 올게요");
            Shop.Phase = ShopPhase.Business;
        }
    }

    int NextOrder()
    {
        int count = orders[Shop.OrderIndex % orders.Length];
        Shop.OrderIndex++;
        return count;
    }
}
