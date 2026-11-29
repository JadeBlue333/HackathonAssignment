using System.Collections;
using UnityEngine;

public class MoneySkillHintTrigger : MonoBehaviour
{
    // =========================================================
    // Hint
    // =========================================================

    [Header("Hint")]

    [SerializeField]
    private HintNotice hintNotice;

    [Tooltip("이 금액 이상을 처음 보유하면 힌트 표시")]
    [SerializeField]
    private int moneyThreshold = 20;

    [Tooltip("조건 성립 후 힌트가 나타나기까지의 시간")]
    [SerializeField]
    private float showDelay = 1f;


    // =========================================================
    // Message
    // =========================================================

    [Header("Message - Korean")]

    [TextArea(2, 5)]
    [SerializeField]
    private string hintMessageKR =
        "키보드 [TAB] 또는 우측 상단\n‘기술 강화 / 도구 보기’ 클릭.\n기술과 가격 확인 후 하단 중앙 ‘구매하기’ 클릭.";


    [Header("Message - English")]

    [TextArea(2, 5)]
    [SerializeField]
    private string hintMessageEN =
        "Press [TAB] or click Upgrade / Tools\nat top right. Select a skill, then click\nPURCHASE at the bottom center.";


    // =========================================================
    // Runtime
    // =========================================================

    private bool isWaiting = false;


    // =========================================================
    // Update
    // =========================================================

    private void Update()
    {
        if (PlayerStatus.Instance == null)
            return;


        // 이미 한 번 보여줬으면 종료
        if (PlayerStatus.Instance.moneySkillHintShown)
            return;


        // 이미 표시 대기 중이면 종료
        if (isWaiting)
            return;


        // 보유 금액이 기준 이상이면 최초 1회 대기 시작
        if (!PlayerStatus.Instance.NeedsFirstShiftTraining &&
            PlayerStatus.Instance.money >= PlayerStatus.Instance.SkillPrice(moneyThreshold))
        {
            StartCoroutine(
                ShowHintAfterDelay()
            );
        }
    }


    // =========================================================
    // Show Hint After Delay
    // =========================================================

    private IEnumerator ShowHintAfterDelay()
    {
        isWaiting = true;


        if (showDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(
                showDelay
            );
        }


        ShowHint();
    }


    // =========================================================
    // Show Hint
    // =========================================================

    private void ShowHint()
    {
        if (PlayerStatus.Instance == null)
        {
            isWaiting = false;
            return;
        }


        // 다른 곳에서 이미 표시 처리된 경우
        if (PlayerStatus.Instance.moneySkillHintShown)
        {
            isWaiting = false;
            return;
        }


        PlayerStatus.Instance.moneySkillHintShown = true;


        if (hintNotice != null)
        {
            hintNotice.Show(
                GetLocalizedMessage()
            );
        }


        isWaiting = false;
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