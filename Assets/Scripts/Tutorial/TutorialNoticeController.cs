using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TutorialNoticeController : MonoBehaviour
{
    [SerializeField] private GameObject tutorialNoticeCanvas;
    [SerializeField] private Button beginShiftButton;
    [SerializeField] private GoToThisScene firstShift;
    [SerializeField] private bool englishNotice;
    private bool starting;

    private void Start()
    {
        bool show = PlayerStatus.Instance != null && PlayerStatus.Instance.NeedsFirstShiftTraining;
        tutorialNoticeCanvas.SetActive(show);
        if (show)
            beginShiftButton.onClick.AddListener(BeginShift);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (tutorialNoticeCanvas.activeInHierarchy && keyboard != null &&
            (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
            BeginShift();
    }

    private void BeginShift()
    {
        bool english = LanguageManager.Instance != null && LanguageManager.Instance.isEnglish;
        if (starting || englishNotice != english || !beginShiftButton.IsInteractable())
            return;

        starting = true;
        beginShiftButton.interactable = false;
        firstShift.nextSceneButton();
    }

    private void OnDestroy()
    {
        if (beginShiftButton != null)
            beginShiftButton.onClick.RemoveListener(BeginShift);
    }
}
