using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewGameModePicker : MonoBehaviour
{
    [Serializable]
    private class Card
    {
        public Button button;
        public TMP_Text title;
        public TMP_Text description;
        public TMP_Text rules;
    }

    [SerializeField] private TMP_Text heading;
    [SerializeField] private TMP_Text menuPath;
    [SerializeField] private Button back;
    [SerializeField] private Card easy;
    [SerializeField] private Card normal;
    [SerializeField] private Card hard;

    public void Show(Action<GameDifficulty> select)
    {
        bool english = LanguageManager.Instance != null && LanguageManager.Instance.isEnglish;
        heading.text = english ? "Select inspection unit" : "검수 로봇 배정";
        menuPath.text = english ? "New game   /   Plutos Industries" : "새 게임   /   플루토스공업";
        back.GetComponentInChildren<TMP_Text>().text = english ? "Back" : "뒤로";
        back.onClick.AddListener(Close);

        SetCard(easy, GameDifficulty.Easy, "AT0805-G", english ? "Guided  /  Easy" : "지원형  /  쉬움",
            english ? "For first-time players." : "처음 플레이하는 분께 추천해요.");
        SetCard(normal, GameDifficulty.Normal, "AT0805-S", english ? "Standard  /  Normal" : "표준형  /  보통",
            english ? "Balance work and fuel." : "검수와 연료를 함께 관리하세요.");
        SetCard(hard, GameDifficulty.Hard, "AT0805-X", english ? "Precision  /  Hard" : "정밀형  /  어려움",
            english ? "Errors cost more trust." : "실수하면 신뢰가 크게 떨어져요.");
        easy.button.Select();

        void SetCard(Card card, GameDifficulty difficulty, string model, string assignment, string description)
        {
            var balance = PlayerStatus.BalanceFor(difficulty);
            card.title.text = $"{model}\n<size=57%>{assignment}</size>";
            card.description.text = description;
            card.rules.text = english
                ? $"Starting funds   {balance.startingCredits} C\nTrust per error   {balance.mistakePenalty}\nRefuel   {balance.refuelPrice} C"
                : $"시작 자금   {balance.startingCredits} C\n오답 신뢰도   {balance.mistakePenalty}\n급유 비용   {balance.refuelPrice} C";
            card.button.onClick.AddListener(() =>
            {
                Close();
                select(difficulty);
            });
        }
    }

    private void Close()
    {
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
