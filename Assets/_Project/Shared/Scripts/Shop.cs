using System;
using UnityEngine;

public enum ShopPhase { Intro, Tutorial, Business, Result }

// 같이 쓰는 값(DEV_PLAN.md "같이 쓰는 값" 표). 이름과 형태를 바꾸지 않는다.
// 여기에는 같이 쓰는 값과 장사 시간·끝 처리만 둔다. 손님·봉투 같은 판매 로직은 Sales/ 폴더에.
public class Shop : MonoBehaviour
{
    [Tooltip("완벽 붕어빵 1개 값(만 원)")]
    public int perfectPrice = 500;
    [Tooltip("장사 시간(초)")]
    public float businessSeconds = 120f;

    public static ShopPhase Phase;
    public static int Money;
    public static int PerfectPrice;
    public static bool EventActive;
    public static int OrderIndex;
    public static int Missed;
    public static int SoldPerfect;
    public static int SoldRaw;
    public static float BaseEyeHeight;
    public static float TimeLeft;

    // (들켰는지, 이유). 120초가 끝나거나 Caught가 불릴 때 한 번만 불린다.
    public static event Action<bool, string> OnEnded;

    void Awake()
    {
        // 씬을 다시 불러 대기 화면으로 갈 때 static이 남지 않게 처음 값으로 돌린다.
        Phase = ShopPhase.Intro;
        Money = 0;
        PerfectPrice = perfectPrice;
        EventActive = false;
        OrderIndex = 0;
        Missed = 0;
        SoldPerfect = 0;
        SoldRaw = 0;
        BaseEyeHeight = 1.6f;
        TimeLeft = businessSeconds;
        OnEnded = null;
    }

    void Update()
    {
        if (Phase == ShopPhase.Business) TimeLeft -= Time.deltaTime;
    }

    // 같은 프레임의 결제가 먼저 들어가도록 끝은 LateUpdate에서 확인한다.
    void LateUpdate()
    {
        if (Phase == ShopPhase.Business && TimeLeft <= 0f) End(false, null);
    }

    // amount: 만 원, position: "+900만" 글자를 띄울 자리
    public static void AddMoney(int amount, Vector3 position)
    {
        if (Phase == ShopPhase.Result) return;
        Money += amount;
    }

    public static void Caught(string reason)
    {
        End(true, reason);
    }

    static void End(bool caught, string reason)
    {
        if (Phase == ShopPhase.Result) return;
        Phase = ShopPhase.Result;
        TimeLeft = Mathf.Max(TimeLeft, 0f);
        OnEnded?.Invoke(caught, reason);
    }
}
