using UnityEngine;

// F6-01 결과 카드(시간이 끝난 엔딩만 8초. 보여 주는 때는 EndingPanel이 정한다).
// 모은 돈과 목표 대비 %, 판 붕어빵(완벽·덜 익음), 탄 붕어빵(Mold.BurntCount, 1구 틀이라 마리 수 = 판 수), 최고 콤보, 놓친 손님.
// 같이 쓰는 값은 읽기만 한다. 최고 콤보는 같이 쓰는 값에 없어서 여기서 Mold.Combo의 최댓값을 센다.
public class ResultCard : MonoBehaviour
{
    public Transform anchor;            // 매대 너머 정면. 비우면 이 오브젝트 자리
    public Font font;
    public int goalMoney = 3500;

    int maxCombo;
    Transform root;
    UnityEngine.UI.Text values;

    void Update()
    {
        if (Shop.Phase != ShopPhase.Result) maxCombo = Mathf.Max(maxCombo, Mold.Combo);
    }

    public void Show()
    {
        if (!root) Build();
        int pct = Mathf.FloorToInt(Shop.Money * 100f / goalMoney);
        string gold = ColorUtility.ToHtmlStringRGB(EndingUI.Gold);
        string money = $"{EndingUI.Man(Shop.Money)} / {EndingUI.Man(goalMoney)} ({pct}%)";
        values.text =
            (Shop.Money >= goalMoney ? $"<color=#{gold}>{money}</color>" : money) + "\n" +
            $"완벽 {Shop.SoldPerfect}마리   덜 익음 {Shop.SoldRaw}마리\n" +
            $"{Mold.BurntCount}마리\n" +
            $"{maxCombo}콤보\n" +
            $"{Shop.Missed}명";
        root.gameObject.SetActive(true);
        Debug.Log($"[ResultCard] {values.text.Replace("\n", " | ")}");
    }

    public void Hide()
    {
        if (root) root.gameObject.SetActive(false);
    }

    void Build()
    {
        var canvas = EndingUI.MakeCanvas("ResultCard", anchor ? anchor : transform, new Vector2(1100, 780));
        root = canvas.transform;
        EndingUI.Box("Bg", root, Vector2.zero, new Vector2(1100, 780), EndingUI.Navy);
        EndingUI.Box("TitleBar", root, new Vector2(0, 310), new Vector2(1100, 160), EndingUI.Brown);
        var title = EndingUI.Label("Title", root, font, new Vector2(0, 310), new Vector2(1000, 140), 90, EndingUI.Orange);
        title.text = "장사 끝!";
        // 왼쪽 이름, 오른쪽 값. 줄 간격이 같아 두 글상자의 줄이 맞는다
        var names = EndingUI.Label("Names", root, font, new Vector2(-300, -70), new Vector2(380, 560), 52, EndingUI.Sky, TextAnchor.MiddleLeft);
        names.lineSpacing = 1.35f;
        names.text = "모은 돈\n판 붕어빵\n탄 붕어빵\n최고 콤보\n놓친 손님";
        values = EndingUI.Label("Values", root, font, new Vector2(200, -70), new Vector2(680, 560), 52, EndingUI.Cream, TextAnchor.MiddleLeft);
        values.lineSpacing = 1.35f;
        root.gameObject.SetActive(false);
    }
}
