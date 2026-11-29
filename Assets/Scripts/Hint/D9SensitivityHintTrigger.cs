using System.Collections;
using UnityEngine;

public class D9SensitivityHintTrigger : MonoBehaviour
{
    [Header("Hint")]

    [SerializeField]
    private HintNotice hintNotice;


    // =========================================================
    // Message
    // =========================================================

    [Header("Message - Korean")]

    [TextArea(2, 5)]
    [SerializeField]
    private string hintMessageKR =
        "회전 감도는 설정에서 조절할 수 있어요.\n키보드 [O]를 누르거나 좌측 상단 톱니바퀴를 클릭하세요.";


    [Header("Message - English")]

    [TextArea(2, 5)]
    [SerializeField]
    private string hintMessageEN =
        "Adjust rotation sensitivity in Settings.\nPress [O] or click the gear at the top left.";


    [Tooltip("D-9 시작 후 힌트가 나타나기까지의 시간")]
    [SerializeField]
    private float showDelay = 2f;


    // =========================================================
    // Start
    // =========================================================

    private IEnumerator Start()
    {
        yield return new WaitUntil(() => PlayerStatus.Instance != null);
        if (PlayerStatus.Instance.currentDay != 9)
            yield break;

        if (showDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(
                showDelay
            );
        }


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