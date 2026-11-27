using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class ExhibitionIdleReturn : MonoBehaviour
{
    [SerializeField, Min(1)] private float idleSeconds = 90f;
    [SerializeField, Min(1)] private float warningSeconds = 20f;
    [SerializeField] private Canvas overlay;
    [SerializeField] private GraphicRaycaster raycaster;
    [SerializeField] private TMP_Text heading;
    [SerializeField] private TMP_Text instructions;
    [SerializeField] private TMP_Text countdown;

    private bool inSessionScene;
    private bool armed;
    private bool returning;
    private double lastActivity;
    private float previousTimeScale;
    private int displayedSeconds = -1;
    private int resumeFrame = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        var prefab = Resources.Load<ExhibitionIdleReturn>("ExhibitionIdleReturn");
        Instantiate(prefab);
    }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        overlay.enabled = raycaster.enabled = false;
        SceneManager.sceneLoaded += OnSceneLoaded;
        InputSystem.onEvent += OnInput;
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        InputSystem.onEvent -= OnInput;
        HideWarning();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        inSessionScene = scene.name != "MainMenu";
        if (!inSessionScene)
        {
            HideWarning();
            returning = armed = false;
        }
    }

    private void Update()
    {
        if (returning) return;
        if (!inSessionScene || !PlayerStatus.ExhibitionSessionActive)
        {
            armed = false;
            HideWarning();
            return;
        }

        double now = Time.realtimeSinceStartupAsDouble;
        if (!armed)
        {
            armed = true;
            lastActivity = now;
        }
        double remaining = lastActivity + idleSeconds + warningSeconds - now;
        if (remaining <= 0)
        {
            returning = true;
            HideWarning();
            PlayerStatus.EndExhibitionSession();
            SceneManager.LoadScene("MainMenu");
            return;
        }
        if (now - lastActivity < idleSeconds) return;

        bool english = LanguageManager.Instance != null && LanguageManager.Instance.isEnglish;
        if (!overlay.enabled)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0;
            heading.text = english ? "Continue playing?" : "체험을 계속할까요?";
            instructions.text = english ? "Click or press a key to continue." : "아무 키나 누르거나 화면을 클릭하면 계속할 수 있어요.";
            overlay.enabled = raycaster.enabled = true;
        }
        int seconds = Mathf.CeilToInt((float)remaining);
        if (displayedSeconds != seconds)
        {
            displayedSeconds = seconds;
            countdown.text = english ? $"Returning to title in {seconds}s" : $"{seconds}초 뒤 타이틀로 돌아갑니다";
        }
    }

    private void OnInput(InputEventPtr input, InputDevice device)
    {
        if (!armed || returning || (!input.IsA<StateEvent>() && !input.IsA<DeltaStateEvent>())) return;
        if (!(device is Keyboard || device is Pointer || device is Gamepad)) return;
        double now = Time.realtimeSinceStartupAsDouble;
        if (now >= lastActivity + idleSeconds + warningSeconds) return;
        bool activity = false;
        foreach (var control in input.EnumerateChangedControls(device))
        {
            if (control is ButtonControl button && button.ReadValueFromEvent(input) > 0.5f)
            {
                activity = true;
                break;
            }
        }
        if (!activity && device is Mouse mouse)
            activity = mouse.delta.ReadValueFromEvent(input).sqrMagnitude >= 4f ||
                       mouse.scroll.ReadValueFromEvent(input).sqrMagnitude > 0f;
        if (!activity && device is Touchscreen touch)
            activity = touch.primaryTouch.delta.ReadValueFromEvent(input).sqrMagnitude >= 4f;
        if (!activity) return;

        lastActivity = now;
        if (overlay.enabled)
        {
            resumeFrame = Time.frameCount;
            HideWarning();
        }
        // Consume the waking input so T, Space or a click cannot act on the game beneath the prompt.
        if (resumeFrame == Time.frameCount) input.handled = true;
    }

    private void HideWarning()
    {
        if (overlay == null || !overlay.enabled) return;
        overlay.enabled = raycaster.enabled = false;
        displayedSeconds = -1;
        Time.timeScale = previousTimeScale;
    }
}
