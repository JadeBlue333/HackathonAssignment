using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;

public class BlackMarketTransition : MonoBehaviour
{
    [Header("To Black Market")]
    [SerializeField] private GoToThisScene goToThisScene;
    [SerializeField] private GameObject greetingPrefab;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string animationStateName = "Knock";

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip knockSound;
    [SerializeField] private AudioClip doorOpenSound;

    [Header("Timing")]
    [SerializeField] private float knockDelay = 1f;
    [SerializeField] private float animationTime = 5f;

    private void Start()
    {
        StartCoroutine(DoorSequence());
    }

    private IEnumerator DoorSequence()
    {
        // 1. 씬 시작 즉시 애니메이션 재생
        if (animator != null)
        {
            animator.Play(animationStateName);
        }

        // 2. 노크 소리까지 대기
        yield return new WaitForSeconds(knockDelay);

        // 3. 노크 소리 재생
        if (audioSource != null && knockSound != null)
        {
            audioSource.PlayOneShot(knockSound);
        }

        // 4. 애니메이션의 남은 시간 대기
        float remainingTime = animationTime - knockDelay;

        if (remainingTime > 0f)
        {
            yield return new WaitForSeconds(remainingTime);
        }

        // 5. 문 열리는 소리
        if (audioSource != null && doorOpenSound != null)
        {
            audioSource.PlayOneShot(doorOpenSound);
        }

        // 6. 다음 씬 이동
        if (goToThisScene != null)
        {
            if (SceneManager.GetActiveScene().name == "BlackMarketTransition")
            {
                bool english = LanguageManager.Instance != null && LanguageManager.Instance.isEnglish;
                if (greetingPrefab != null)
                    yield return GreetPlayer(english);
                goToThisScene.sceneName = english ? "BlackMarket_EN" : "BlackMarket";
            }
            goToThisScene.nextSceneButton();
        }
        else
        {
            Debug.LogWarning("GoToThisScene이 연결되지 않았습니다.");
        }
    }

    private IEnumerator GreetPlayer(bool english)
    {
        var panel = Instantiate(greetingPrefab);
        var layout = panel.transform.Find(english ? "Canvas_EN" : "Canvas_KR");
        layout.gameObject.SetActive(true);
        var caption = layout.Find("Line").GetComponent<TMP_Text>();
        layout.Find("Name").GetComponent<TMP_Text>().text = english ? "Black market dealer" : "암상인";
        layout.Find("Instruction").GetComponent<TMP_Text>().text = english ? "[SPACE] or click" : "[SPACE] 또는 클릭";
        // Settlement has already advanced the date when the merchant knocks.
        int day = PlayerStatus.Instance != null ? PlayerStatus.Instance.currentDay : 6;
        if (day == 6)
        {
            yield return Say(english
                ? "Keep your voice down. Is that inspection mic off?\nMy stock doesn't come with company serial numbers."
                : "쉿. 검수대 마이크는 껐나?\n내 물건엔 회사 일련번호가 안 붙거든.");
            yield return Say(english
                ? "Human parts. Go on, take a look.\nShort on Creta? I'll flip you for it."
                : "인간 부품이야. 어디, 한번 볼 텐가?\n크레타가 모자라면 동전 한 판 해도 좋고.");
        }
        else if (day == 3)
            yield return Say(english ? "You left the door ajar for me.\nSee anything you liked last time?"
                : "이번엔 문을 열어 뒀군.\n지난번에 눈여겨본 물건이라도 있나?");
        else
            yield return Say(english ? "Last delivery. I won't be back tomorrow.\nTake a good look before I pack up."
                : "오늘이 마지막 배달이야. 내일은 안 와.\n짐 싸기 전에 천천히 봐.");
        var player = PlayerStatus.Instance;
        if (player != null && player.MarketBodyDiscount > 0 && !player.humanBody)
            yield return Say(english
                ? "Fallen out of favor at work? I can cut you a deal on the body.\nThat discount is between us."
                : "요즘 회사 눈 밖에 났다며. 몸값은 좀 빼주지.\n할인 얘기는 우리끼리만 하자고.");
        panel.SetActive(false);
        Destroy(panel);

        IEnumerator Say(string line)
        {
            caption.text = line;
            caption.maxVisibleCharacters = 0;
            float elapsed = 0;
            while (caption.maxVisibleCharacters < line.Length)
            {
                yield return null;
                if (AdvancePressed()) break;
                elapsed += Time.unscaledDeltaTime;
                caption.maxVisibleCharacters = Mathf.FloorToInt(elapsed / .03f);
            }
            caption.maxVisibleCharacters = int.MaxValue;
            // Completing the typewriter and advancing the line take separate presses.
            do { yield return null; }
            while (!AdvancePressed());
        }
    }

    private static bool AdvancePressed() =>
        Keyboard.current?.spaceKey.wasPressedThisFrame == true || Pointer.current?.press.wasPressedThisFrame == true;
}
