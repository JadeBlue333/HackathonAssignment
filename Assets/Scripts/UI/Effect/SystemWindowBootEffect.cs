using System.Collections;
using UnityEngine;

public class SystemWindowBootEffect : MonoBehaviour
{
    [Header("Canvas")]
    [SerializeField]
    private CanvasGroup windowCanvasGroup;

    [SerializeField] private CanvasGroup startPrompt;


    [Header("Boot Effect")]
    [SerializeField]
    private float startDelay = 0.3f;


    [Header("Sound")]
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip bootSound;

    [Range(0f, 1f)]
    [SerializeField]
    private float bootSoundVolume = 1f;


    private void OnEnable()
    {
        // 이미 튜토리얼을 완료한 경우 실행하지 않음
        if (PlayerStatus.Instance != null &&
            PlayerStatus.Instance.tutorialCompleted)
        {
            return;
        }

        StartCoroutine(BootEffect());
    }


    private IEnumerator BootEffect()
    {
        windowCanvasGroup.alpha = 0f;
        startPrompt.alpha = 0f;

        yield return new WaitForSecondsRealtime(startDelay);


        // 등장 사운드
        if (audioSource != null &&
            bootSound != null)
        {
            audioSource.PlayOneShot(
                bootSound,
                bootSoundVolume
            );
        }


        // 첫 번째 점멸
        windowCanvasGroup.alpha = 1f;
        yield return new WaitForSecondsRealtime(0.05f);

        windowCanvasGroup.alpha = 0f;
        yield return new WaitForSecondsRealtime(0.08f);


        // 두 번째 점멸
        windowCanvasGroup.alpha = 1f;
        yield return new WaitForSecondsRealtime(0.03f);

        windowCanvasGroup.alpha = 0f;
        yield return new WaitForSecondsRealtime(0.05f);


        // 세 번째 점멸
        windowCanvasGroup.alpha = 0.5f;
        yield return new WaitForSecondsRealtime(0.04f);

        windowCanvasGroup.alpha = 1f;

        const float pulsePeriod = 2f;
        const float dimAlpha = 0.45f;
        float pulseStart = Time.unscaledTime;
        while (true)
        {
            float phase = (Time.unscaledTime - pulseStart) * (2f * Mathf.PI / pulsePeriod);
            startPrompt.alpha = Mathf.Lerp(dimAlpha, 1f, (1f + Mathf.Cos(phase)) * 0.5f);
            yield return null;
        }
    }
}