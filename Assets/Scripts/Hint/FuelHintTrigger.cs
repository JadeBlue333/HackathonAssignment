using UnityEngine;

public class FuelHintTrigger : MonoBehaviour
{
    [Header("Hint")]

    [SerializeField]
    private HintNotice hintNotice;

    [SerializeField]
    private int fuelThreshold = 35;
    private bool firstWarningPendingRecovery;


    // =========================================================
    // Message
    // =========================================================

    [Header("Message - Korean")]

    [TextArea(2, 5)]
    [SerializeField]
    private string hintMessageKR =
        "연료가 부족하면 일찍 퇴근할 수 있어요.\n키보드 [P]를 누르거나 우측 상단 ‘업무 종료하기’를 클릭하세요.";


    [Header("Message - English")]

    [TextArea(2, 5)]
    [SerializeField]
    private string hintMessageEN =
        "Low fuel? Finish your shift early.\nPress [P] or click End Work at top right.";


    // =========================================================
    // Update
    // =========================================================

    private void Update()
    {
        if (PlayerStatus.Instance == null)
            return;


        if (PlayerStatus.Instance.fuelLowHintShown)
            return;

        if (!PlayerStatus.Instance.fuelWarningAcknowledged && PlayerStatus.Instance.fuel <= fuelThreshold)
            firstWarningPendingRecovery = true;
        if (PlayerStatus.Instance.fuel > fuelThreshold)
            firstWarningPendingRecovery = false;
        if (firstWarningPendingRecovery || FirstStatWarning.BlocksInput)
            return;

        if (PlayerStatus.Instance.fuel <= fuelThreshold)
        {
            ShowHint();
        }
    }


    // =========================================================
    // Show Hint
    // =========================================================

    private void ShowHint()
    {
        PlayerStatus.Instance.fuelLowHintShown = true;


        if (hintNotice != null)
        {
            hintNotice.Show(
                GetLocalizedMessage()
            );
        }
    }


    // =========================================================
    // Localized Message
    // =========================================================

    private string GetLocalizedMessage()
    {
        if (LanguageManager.Instance == null)
        {
            return hintMessageKR;
        }


        return LanguageManager.Instance.isEnglish
            ? hintMessageEN
            : hintMessageKR;
    }
}
