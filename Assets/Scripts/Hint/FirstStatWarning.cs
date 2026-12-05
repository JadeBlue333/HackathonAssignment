using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class FirstStatWarning : MonoBehaviour
{
    [SerializeField] private TMP_Text message;
    [SerializeField] private Button confirm;
    private static FirstStatWarning active;
    private static int dismissedFrame = -1;
    private int openedFrame;
    private bool fuel;
    private bool trust;
    private GameObject previousSelection;

    public static bool BlocksInput => active != null || Time.frameCount == dismissedFrame;

    public static bool Needed(PlayerStatus player)
    {
        int projectedTrust = player.trust + player.trustChange;
        return player.fuel > 0 && projectedTrust > 0 && !player.NeedsFirstShiftTraining
            && ((!player.fuelWarningAcknowledged && player.fuel <= 35)
                || (!player.trustWarningAcknowledged && projectedTrust <= 20));
    }

    public static void Show(PlayerStatus player)
    {
        if (BlocksInput || !Needed(player)) return;
        active = Instantiate(Resources.Load<GameObject>("FirstStatWarning")).GetComponent<FirstStatWarning>();
        active.Open(player);
    }

    private void Open(PlayerStatus player)
    {
        openedFrame = Time.frameCount;
        fuel = !player.fuelWarningAcknowledged && player.fuel <= 35;
        trust = !player.trustWarningAcknowledged && player.trust + player.trustChange <= 20;
        bool english = LanguageManager.Instance != null && LanguageManager.Instance.isEnglish;
        string fuelText = english
            ? $"Low fuel detected. Remaining capacity: {player.fuel}%.\nEarly shutdown ([P]) and refueling at settlement recommended."
            : $"연료 부족 감지. 잔량 {player.fuel}%.\n조기 업무 종료([P]) 및 정산 시 급유 권장.";
        int projectedTrust = player.trust + player.trustChange;
        string trustText = english
            ? $"Projected trust: {projectedTrust}/100. Unit decommissioned at zero.\nManual review recommended before next inspection."
            : $"예상 신뢰도 {projectedTrust}/100. 0 도달 시 기체 폐기.\n다음 검수 전 매뉴얼 열람 권장.";
        string body = fuel && trust ? fuelText + "\n\n" + trustText : fuel ? fuelText : trustText;
        string title = english ? "SYSTEM WARNING" : "시스템 경고";
        string prompt = english ? "[SPACE] or click to resume" : "[SPACE] 또는 클릭으로 업무 재개";
        message.text = $"<color=#FF9C56>{title}</color>\n\n{body}\n\n<size=78%><color=#78D9E2>{prompt}</color></size>";
        if (EventSystem.current != null)
        {
            previousSelection = EventSystem.current.currentSelectedGameObject;
            EventSystem.current.SetSelectedGameObject(null);
        }
        confirm.onClick.AddListener(Acknowledge);
    }

    private void Update()
    {
        if (Keyboard.current?.spaceKey.wasPressedThisFrame == true)
            Acknowledge();
    }

    private void Acknowledge()
    {
        if (Time.frameCount <= openedFrame || active != this) return;
        PlayerStatus.Instance.fuelWarningAcknowledged |= fuel;
        PlayerStatus.Instance.trustWarningAcknowledged |= trust;
        dismissedFrame = Time.frameCount;
        active = null;
        if (previousSelection != null && previousSelection.activeInHierarchy && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(previousSelection);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
