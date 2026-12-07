using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReportGuide : MonoBehaviour
{
    private const string SeenKey = "ReportGuideSeen";
    [SerializeField] private GameObject card;
    [SerializeField] private TMP_Text heading;
    [SerializeField] private TMP_Text message;
    [SerializeField] private Button toggle;
    [SerializeField] private TMP_Text toggleLabel;
    [SerializeField] private TMP_Text fuelWarning;
    private bool english;

    public void OpenReport(string notice, bool firstDay, bool isEnglish)
    {
        english = isEnglish;
        heading.text = english ? "Settlement guide" : "정산 안내";
        message.text = notice;
        toggle.onClick.AddListener(ToggleGuide);
        bool firstVisit = firstDay && PlayerPrefs.GetInt(SeenKey, 0) == 0;
        SetOpen(firstVisit);
        if (firstVisit)
        {
            PlayerPrefs.SetInt(SeenKey, 1);
            PlayerPrefs.Save();
        }
    }

    public void UpdateFuelWarning(bool emptyTomorrow, bool canBuy)
    {
        fuelWarning.gameObject.SetActive(emptyTomorrow);
        if (emptyTomorrow)
            fuelWarning.text = english
                ? (canBuy ? "Next shift fuel is 0. Select refuel to continue." : "Next shift fuel is 0. Insufficient credits to refuel.")
                : (canBuy ? "다음 근무 연료가 0입니다. 급유를 선택하세요." : "다음 근무 연료가 0입니다. 급유할 크레타가 부족합니다.");
    }

    private void ToggleGuide() => SetOpen(!card.activeSelf);

    private void SetOpen(bool open)
    {
        card.SetActive(open);
        toggleLabel.text = english
            ? (open ? "Close guide  −" : "View guide  +")
            : (open ? "안내 닫기  −" : "안내 보기  +");
    }
}