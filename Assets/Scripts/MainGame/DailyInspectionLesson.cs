using TMPro;
using UnityEngine;

public class DailyInspectionLesson : MonoBehaviour
{
    public enum Topic
    {
        SealedBox = 2,
        CombinedDefects = 3,
        ColorException = 4,
        SurfaceStain = 6,
        BladeCount = 7
    }

    [SerializeField] private TMP_Text message;
    public Topic Subject { get; private set; }
    private bool usedRetry;

    public static bool IsScheduled(int day) => System.Enum.IsDefined(typeof(Topic), day);

    public void Prepare(int day)
    {
        Subject = (Topic)day;
        usedRetry = false;
    }

    public void RemindToOpen()
    {
        ShowMessage("파란 봉인이 대각선 검은 띠를 덮고 있어요. 상자를 열어 모터를 확인하세요.\n" + InspectionControls.OpenedKr,
            "The blue seal covers the diagonal black strip. Open the box to inspect the motor.\n" + InspectionControls.OpenedEn);
    }

    public bool OfferRetry()
    {
        if (usedRetry)
            return false;
        usedRetry = true;
        ShowClue(true);
        return true;
    }

    public void ShowClue(bool retry = false)
    {
        switch (Subject)
        {
            case Topic.BladeCount:
                if (retry)
                    Show("앞뒤 날개 수가 다릅니다. 색이 같아도 한 등급 낮추세요.",
                        "The blade counts differ. Lower the grade once, even when the colors match.");
                else
                    Show("한쪽 날개를 센 뒤 모터를 뒤집어 반대쪽과 비교하세요.",
                        "Count the blades on one side, then turn the motor and compare.");
                break;
            case Topic.SurfaceStain:
                if (retry)
                    Show("몸통의 얼룩도 불량 한 건입니다. 이 모터의 등급을 다시 골라 보세요.",
                        "The stain on the casing counts as one defect. Choose the grade again.");
                else
                    Show("모터를 돌려 몸통 표면을 살펴보세요.",
                        "Turn the motor and inspect the surface of the casing.");
                break;
            case Topic.ColorException:
                if (retry)
                    Show("오늘은 앞뒤 색이 달라도 감점하지 않습니다. 다른 불량이 있는지 보세요.",
                        "Different colors carry no penalty today. Check for other defects.");
                else
                    Show("오늘은 프로펠러 색이 달라도 됩니다. 앞뒤 날개 수와 몸통을 확인하세요.",
                        "Different colors are allowed today. Check the blade counts and the casing.");
                break;
            case Topic.CombinedDefects:
                if (retry)
                    Show("몸통 얼룩 한 건, 앞뒤 색 차이 한 건입니다. 두 등급 낮춰 보세요.",
                        "One stain and one color mismatch. Lower the grade twice.");
                else
                    Show("오늘은 색 차이도 다시 셉니다. 몸통과 앞뒤 날개를 모두 살펴보세요.",
                        "Color differences count again. Inspect the casing and both propellers.");
                break;
            case Topic.SealedBox:
                if (retry)
                    Show("검은 띠가 파란 봉인 위에 있고 상자도 온전합니다.",
                        "The black strip is on top of the intact seal.");
                else
                    Show("상자를 열기 전에 옆면까지 돌려 봉인이 온전한지 확인하세요.",
                        "Before opening the box, turn it and check that the seal is intact.");
                break;
        }
    }

    private void Show(string korean, string english)
    {
        bool box = Subject == Topic.SealedBox;
        ShowMessage(korean + "\n" + (box ? InspectionControls.UnopenedKr : InspectionControls.GradeKr),
            english + "\n" + (box ? InspectionControls.UnopenedEn : InspectionControls.GradeEn));
    }

    private void ShowMessage(string korean, string english)
    {
        bool en = LanguageManager.Instance != null && LanguageManager.Instance.isEnglish;
        string heading = en ? "INSPECTION UPDATE" : "검수 지침 갱신";
        message.text = $"<size=80%><color=#FF9559>{heading}</color></size>\n{(en ? english : korean)}";
        gameObject.SetActive(true);
    }
}
