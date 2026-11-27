using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewGameModePicker : MonoBehaviour
{
    [SerializeField] private TMP_Text heading;
    [SerializeField] private Button exhibition;
    [SerializeField] private Button standard;
    [SerializeField] private Button back;

    [SerializeField] private TMP_Text menuPath;
    [SerializeField] private Image stepTwo;
    [SerializeField] private TMP_Text firstTitle;
    [SerializeField] private TMP_Text secondTitle;
    [SerializeField] private TMP_Text firstDescription;
    [SerializeField] private TMP_Text secondDescription;
    [SerializeField] private TMP_Text firstRules;
    [SerializeField] private TMP_Text secondRules;
    [SerializeField] private Image firstIcon;
    [SerializeField] private Sprite clockSymbol;
    [SerializeField] private Sprite parcelSymbol;

    private Action<bool, GameDifficulty> onStart;
    private bool english;
    private bool choosingDifficulty;
    private bool exhibitionMode = true;

    public void Show(Action<bool, GameDifficulty> select)
    {
        onStart = select;
        english = LanguageManager.Instance != null && LanguageManager.Instance.isEnglish;
        exhibition.onClick.AddListener(() => Choose(true));
        standard.onClick.AddListener(() => Choose(false));
        back.onClick.AddListener(GoBack);
        back.GetComponentInChildren<TMP_Text>().text = english ? "Back" : "뒤로";
        ShowModes();
    }

    private void ShowModes()
    {
        choosingDifficulty = false;
        heading.text = english ? "Select play mode" : "플레이 모드 선택";
        ShowPath(null);
        firstIcon.sprite = clockSymbol;
        SetCard(firstTitle, firstDescription, firstRules,
            english ? "Exhibition" : "전시 체험",
            english ? "Kronos writes after your first paid check." : "첫 유료 검수 뒤 크로노스의 채팅이 와요.",
            ShiftLength(90));
        SetCard(secondTitle, secondDescription, secondRules,
            english ? "Standard" : "일반 플레이",
            english ? "Take your time inspecting each return." : "반품을 차근차근 살피며 하루를 보내세요.",
            ShiftLength(180));
        (exhibitionMode ? exhibition : standard).Select();
    }

    private void Choose(bool firstOption)
    {
        if (choosingDifficulty)
        {
            Close();
            onStart(exhibitionMode, firstOption ? GameDifficulty.Easy : GameDifficulty.Normal);
            return;
        }

        exhibitionMode = firstOption;
        choosingDifficulty = true;
        heading.text = english ? "Select difficulty" : "난이도 선택";
        ShowPath(exhibitionMode ? (english ? "Exhibition" : "전시 체험") : (english ? "Standard" : "일반 플레이"));
        firstIcon.sprite = parcelSymbol;
        SetDifficultyLabel(firstTitle, firstDescription, firstRules, GameDifficulty.Easy, english ? "Easy" : "쉬움",
            english ? "Recommended for first-time players" : "처음 플레이하는 분께 추천해요");
        SetDifficultyLabel(secondTitle, secondDescription, secondRules, GameDifficulty.Normal, english ? "Normal" : "보통",
            english ? "For experienced inspectors" : "검수에 익숙한 분께 추천해요");
        exhibition.Select();
    }

    private void ShowPath(string mode)
    {
        string root = english ? "New game" : "새 게임";
        menuPath.text = mode == null ? root : $"{root}   /   {mode}";
        stepTwo.canvasRenderer.SetAlpha(mode == null ? 0.25f : 1f);
    }

    private string ShiftLength(int seconds)
    {
        return english ? $"<color=#C9D2D5>Base shift</color>    {seconds} sec"
                       : $"<color=#C9D2D5>기본 근무</color>    {seconds}초";
    }

    private void SetDifficultyLabel(TMP_Text titleLabel, TMP_Text descriptionLabel, TMP_Text rulesLabel,
        GameDifficulty difficulty, string title, string description)
    {
        int credits = PlayerStatus.StartingCreditsFor(difficulty);
        int penalty = PlayerStatus.BaseMistakePenaltyFor(difficulty);
        string rules = english
            ? $"<color=#C9D2D5>Funds</color>  {credits} C      <color=#C9D2D5>Trust per error</color>  {penalty}"
            : $"<color=#C9D2D5>시작 자금</color>  {credits} C      <color=#C9D2D5>오답 신뢰도</color>  {penalty}";
        SetCard(titleLabel, descriptionLabel, rulesLabel, title, description, rules);
    }

    private static void SetCard(TMP_Text titleLabel, TMP_Text descriptionLabel, TMP_Text rulesLabel,
        string title, string description, string rules)
    {
        titleLabel.text = title;
        descriptionLabel.text = description;
        rulesLabel.text = rules;
    }

    private void GoBack()
    {
        if (choosingDifficulty)
            ShowModes();
        else
            Close();
    }

    private void Close()
    {
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
