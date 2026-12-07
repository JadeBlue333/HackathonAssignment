using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReportUI : MonoBehaviour
{
    [SerializeField] private TMP_Text reportTitle;

    [Header("Money")]
    [SerializeField] private TMP_Text originalMoneyText;
    [SerializeField] private TMP_Text earnedMoneyText;
    [SerializeField] private TMP_Text fuelLeftText;
    [SerializeField] private TMP_Text finalMoneyText;

    [Header("Trust")]
    [SerializeField] private TMP_Text comboNum;
    [SerializeField] private TMP_Text mistakeNum;
    [SerializeField] private TMP_Text finalTrustText;

    [Header("Most frequent inspection mistake")]
    [SerializeField] private TMP_Text topMistakeReason;
    [SerializeField] private TMP_Text topMistakeCount;

    [Header("Fuel Purchase")]
    public Toggle fuelToggle;

    [SerializeField] private TMP_Text fuelPriceText;
    [SerializeField] private TMP_Text reportNotice;
    private bool selectionLocked;
    private ReportGuide guide;

    private void Start()
    {
        var player = PlayerStatus.Instance;
        string workDay = player.currentDay == 0 ? "D-DAY" : $"D-{player.currentDay}";
        string dateOffset = LanguageManager.Instance.isEnglish ? "0.01em" : "0.04em";
        reportTitle.text = $"<voffset={dateOffset}><size=72%><color=#FFC493>{workDay}</color></size></voffset><space=0.6em>{reportTitle.text}";
        fuelPriceText.text = $"- {player.RefuelPrice}";
        fuelToggle.onValueChanged.AddListener(OnFuelToggleChanged);
        RefreshUI();
        ShowTopMistake();
        if (reportNotice == null)
            return;

        bool english = LanguageManager.Instance.isEnglish;
        if (player.currentDay == 0)
        {
            reportNotice.text = english
                ? "Final shift complete. Review your balance and trust, then select Power OFF."
                : "마지막 근무를 마쳤습니다. 잔액과 신뢰도를 확인한 뒤 [전원 OFF]를 누르세요.";
        }
        else if (!RefuelImprovesTomorrow(player))
        {
            reportNotice.text = english
                ? "Refueling would leave tomorrow’s fuel unchanged. Select Power OFF to confirm."
                : "급유해도 내일 연료가 같아 구매할 수 없습니다. [전원 OFF]를 누르면 정산이 확정됩니다.";
        }
        else if (player.currentDay == 9)
        {
            bool canBuy = player.money + player.earnings >= player.RefuelPrice;
            if (LanguageManager.Instance.isEnglish)
                reportNotice.text = canBuy
                    ? "First shift complete.\nToggle fuel to compare tomorrow’s fuel and your balance.\nSelect Power OFF to confirm."
                    : $"First shift complete.\nFuel costs {player.RefuelPrice} C. Check tomorrow’s fuel and your balance.\nSelect Power OFF to confirm.";
            else
                reportNotice.text = canBuy
                    ? "첫 근무를 마쳤습니다.\n연료 구매를 켜고 꺼서 내일 연료와 잔액을 비교하세요.\n[전원 OFF]를 누르면 정산이 확정됩니다."
                    : $"첫 근무를 마쳤습니다.\n연료 구매에는 {player.RefuelPrice} C가 필요합니다. 내일 연료와 잔액을 확인하세요.\n[전원 OFF]를 누르면 정산이 확정됩니다.";
        }
    }

    public void ShowReportGuide()
    {
        if (guide != null) return;
        var prefab = Resources.Load<GameObject>("ReportGuide");
        guide = Instantiate(prefab, fuelLeftText.transform.parent).GetComponent<ReportGuide>();
        var player = PlayerStatus.Instance;
        guide.OpenReport(reportNotice.text, player.currentDay == 9, LanguageManager.Instance.isEnglish);
        RefreshUI();
    }

    private void ShowTopMistake()
    {
        var player = PlayerStatus.Instance;
        bool hasReason = player.DailyMistakes.TryGetMostFrequent(out var criterion, out int count);
        topMistakeReason.gameObject.SetActive(hasReason);
        if (!hasReason)
            return;

        bool english = LanguageManager.Instance.isEnglish;
        string heading = english ? "Top miss" : "최다 실수";
        string reason = DailyInspectionMistakes.GetLabel(criterion, english);
        topMistakeReason.text = $"<size=90%><color=#E19C79>{heading}</color></size><pos=58>{reason}";
        topMistakeCount.text = english ? $"×{count}" : $"{count}회";
    }

    private void OnDestroy()
    {
        if (fuelToggle != null)
            fuelToggle.onValueChanged.RemoveListener(OnFuelToggleChanged);
    }

    public void LockFuelSelection()
    {
        selectionLocked = true;
        fuelToggle.interactable = false;
    }

    public void ApplyFuelPurchase(PlayerStatus player)
    {
        if (fuelToggle.isOn && RefuelImprovesTomorrow(player) && player.SpendMoney(player.RefuelPrice))
            player.AddFuel(PlayerStatus.RefuelAmount);
    }

    private void OnFuelToggleChanged(bool isOn)
    {
        RefreshUI();
    }

    private static int ProjectFuel(PlayerStatus player, bool refuel)
    {
        if (player.currentDay == 0)
            return player.fuel;

        int fuel = refuel ? Mathf.Min(PlayerStatus.MaxFuel, player.fuel + PlayerStatus.RefuelAmount) : player.fuel;
        int overnightFuel = Mathf.Max(0, fuel - PlayerStatus.OvernightFuelCost);
        return Mathf.Min(PlayerStatus.MaxFuel, overnightFuel + player.GetFuelRecoveryAmount());
    }

    private static bool RefuelImprovesTomorrow(PlayerStatus player)
    {
        return ProjectFuel(player, true) > ProjectFuel(player, false);
    }

    private static string FuelBreakdown(PlayerStatus player, bool refuel, int nextFuel, bool english)
    {
        int added = refuel ? Mathf.Min(PlayerStatus.RefuelAmount, PlayerStatus.MaxFuel - player.fuel) : 0;
        int beforeNight = player.fuel + added;
        int standby = Mathf.Min(PlayerStatus.OvernightFuelCost, beforeNight);
        int recovery = nextFuel - (beforeNight - standby);
        string details = $"<color=#E1E4E4>{(english ? "Shift end" : "퇴근 시")} {player.fuel}</color>";
        if (added > 0)
            details += $"<space=0.8em><color=#65DAE9>{(english ? "Refuel" : "급유")} +{added}</color>";
        details += $"<space=0.8em><color=#FFAB6B>{(english ? "Standby power" : "대기전력")} −{standby}</color>";
        if (recovery > 0)
            details += $"<space=0.8em><color=#65DAE9>{(english ? "Recovery" : "자동 회복")} +{recovery}</color>";
        string offset = english ? "0em" : "0.05em";
        return $"<voffset={offset}><size=88%>{details}</size></voffset><space=1.4em><color=#C1F2F4>{(english ? "Next shift fuel" : "다음 근무 연료")}</color><space=0.4em><b><color=#6DE6F4>{nextFuel}</color></b>";
    }

    private void RefreshUI()
    {
        PlayerStatus ps = PlayerStatus.Instance;
        int totalMoney = ps.money + ps.earnings;
        bool canBuy = totalMoney >= ps.RefuelPrice && RefuelImprovesTomorrow(ps);
        fuelToggle.interactable = canBuy && !selectionLocked;
        if (!canBuy)
            fuelToggle.SetIsOnWithoutNotify(false);

        if (fuelToggle.isOn)
            totalMoney -= ps.RefuelPrice;

        int fuel = ProjectFuel(ps, fuelToggle.isOn);
        bool english = LanguageManager.Instance.isEnglish;
        if (ps.currentDay == 0)
            fuelLeftText.text = english ? $"Final Fuel Remaining: {fuel}" : $"최종 잔여 연료: {fuel}";
        else
            fuelLeftText.text = FuelBreakdown(ps, fuelToggle.isOn, fuel, english);

        if (guide != null)
            guide.UpdateFuelWarning(ps.currentDay > 0 && fuel == 0, canBuy);

        originalMoneyText.text = $"{ps.money}C";
        earnedMoneyText.text = $"{ps.earnings}C";
        finalMoneyText.text = $"{totalMoney}C";

        comboNum.text = $"{ps.successNumber}";
        mistakeNum.text = $"{ps.mistakeNumber}";
        if (ps.trust + ps.trustChange < 0)
        {
            finalTrustText.text = "0";
        }
        else if (ps.trust + ps.trustChange > 100)
        {
            finalTrustText.text = "100";
        }
        else
            finalTrustText.text = $"{ps.trust + ps.trustChange}";
    }
}