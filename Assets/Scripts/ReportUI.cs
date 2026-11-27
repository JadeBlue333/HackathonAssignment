using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReportUI : MonoBehaviour
{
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

    private void Start()
    {
        var player = PlayerStatus.Instance;
        fuelPriceText.text = $"- {player.RefuelPrice}";
        fuelToggle.onValueChanged.AddListener(OnFuelToggleChanged);
        RefreshUI();
        ShowTopMistake();
        if (player.currentDay == 9 && reportNotice != null)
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
        if (fuelToggle.isOn && player.SpendMoney(player.RefuelPrice))
            player.AddFuel(PlayerStatus.RefuelAmount);
    }

    private void OnFuelToggleChanged(bool isOn)
    {
        RefreshUI();
    }

    private void RefreshUI()
    {
        PlayerStatus ps = PlayerStatus.Instance;
        int totalMoney = ps.money + ps.earnings;
        bool canBuy = totalMoney >= ps.RefuelPrice;
        fuelToggle.interactable = canBuy && !selectionLocked;
        if (!canBuy)
            fuelToggle.SetIsOnWithoutNotify(false);

        int fuel = ps.fuel;
        if (fuelToggle.isOn)
        {
            totalMoney -= ps.RefuelPrice;
            fuel = Mathf.Min(PlayerStatus.MaxFuel, fuel + PlayerStatus.RefuelAmount);
        }
        if (ps.currentDay > 0)
        {
            fuel = Mathf.Max(0, fuel - PlayerStatus.OvernightFuelCost);
            fuel = Mathf.Min(PlayerStatus.MaxFuel, fuel + ps.GetFuelRecoveryAmount());
        }
        fuelLeftText.text = LanguageManager.Instance.isEnglish
            ? $"Expected Fuel Tomorrow: {fuel}" : $"내일 예상 연료: {fuel}";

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