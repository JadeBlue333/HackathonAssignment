using UnityEngine;

public class NewGameButton : MonoBehaviour
{
    [SerializeField] private GoToThisScene goToThisScene;
    [SerializeField] private GoToThisScene goToThisScene2;
    [SerializeField] private GameObject resetConfirmPanel;
    [SerializeField] private NewGameModePicker modePickerPrefab;

    private NewGameModePicker picker;
    private bool exhibition;
    private GameDifficulty difficulty;
    private bool starting;

    private bool CanContinue => PlayerStatus.Instance != null && PlayerStatus.Instance.hasStarted;

    public void OnClickNewGame()
    {
        if (starting || picker != null || resetConfirmPanel.activeSelf)
            return;

        if (modePickerPrefab == null)
        {
            SelectMode(false, GameDifficulty.Normal);
            return;
        }

        picker = Instantiate(modePickerPrefab, resetConfirmPanel.transform.parent);
        picker.Show(SelectMode);
    }

    private void SelectMode(bool selectedExhibition, GameDifficulty selectedDifficulty)
    {
        exhibition = selectedExhibition;
        difficulty = selectedDifficulty;
        if (CanContinue)
            resetConfirmPanel.SetActive(true);
        else
            ConfirmNewGame();
    }

    public void ConfirmNewGame()
    {
        if (starting)
            return;

        starting = true;
        PlayerStatus.PrepareNewGame(exhibition, difficulty);
        if (PlayerStatus.Instance != null)
            Destroy(PlayerStatus.Instance.gameObject);

        resetConfirmPanel.SetActive(false);
        goToThisScene.nextSceneButton();
    }

    public void OnClickContinue()
    {
        if (CanContinue && !starting)
            goToThisScene2.nextSceneButton();
    }
}
