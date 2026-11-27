using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ManualPopup : MonoBehaviour, IPointerClickHandler
{
    [Header("Manual Image")]
    [SerializeField] private Image manualImage;

    [Header("Manual Pages")]
    [SerializeField] private Sprite[] manualPages;

    private int currentPage = 0;
    private GameObject settingsKeyLabel;

    // The first manual illustration has the old shortcut baked into both language versions.
    private void CreateSettingsKeyLabel()
    {
        settingsKeyLabel = new GameObject("Settings shortcut", typeof(RectTransform), typeof(Image));
        var rect = settingsKeyLabel.GetComponent<RectTransform>();
        rect.SetParent(manualImage.rectTransform, false);
        rect.anchorMin = new Vector2(0.056f, 0.903f);
        rect.anchorMax = new Vector2(0.102f, 0.95f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        var background = settingsKeyLabel.GetComponent<Image>();
        background.color = new Color32(133, 224, 248, 255);
        background.raycastTarget = false;

        var text = new GameObject("Key", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        text.rectTransform.SetParent(rect, false);
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = text.rectTransform.offsetMax = Vector2.zero;
        text.text = "[O]";
        text.color = new Color32(13, 17, 20, 255);
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = true;
        text.fontSizeMin = 8;
        text.fontSizeMax = 36;
        text.raycastTarget = false;
    }


    private void Start()
    {
        ShowPage();
    }


    // =========================================================
    // UI Click
    // =========================================================

    public void OnPointerClick(PointerEventData eventData)
    {
        // 우클릭만 반응
        if (eventData.button != PointerEventData.InputButton.Right)
            return;

        NextPage();
    }


    // =========================================================
    // 다음 페이지
    // =========================================================

    private void NextPage()
    {
        if (manualPages == null ||
            manualPages.Length == 0)
            return;

        currentPage++;

        // 8 다음에는 다시 1
        if (currentPage >= manualPages.Length)
        {
            currentPage = 0;
        }

        ShowPage();
    }


    // =========================================================
    // 현재 페이지 표시
    // =========================================================

    private void ShowPage()
    {
        if (manualImage == null)
            return;

        if (manualPages == null ||
            manualPages.Length == 0)
            return;

        manualImage.sprite = manualPages[currentPage];
        if (settingsKeyLabel == null)
            CreateSettingsKeyLabel();
        settingsKeyLabel.SetActive(currentPage == 0);
    }


    // =========================================================
    // 첫 페이지로 초기화
    // =========================================================

    public void ResetPage()
    {
        currentPage = 0;
        ShowPage();
    }
}