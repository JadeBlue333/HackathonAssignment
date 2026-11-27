using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance;

#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern void DDaySetWebLanguage(int isEnglish);
#endif


    // =========================================================
    // Language
    // =========================================================

    [Header("Language")]

    public bool isEnglish = false;


    // =========================================================
    // Language Canvas
    // =========================================================

    private readonly List<CanvasGroup> canvasKR = new List<CanvasGroup>();
    private readonly List<CanvasGroup> canvasEN = new List<CanvasGroup>();


    // =========================================================
    // Tagged Objects
    // =========================================================

    private readonly List<GameObject> koreanObjects =
        new List<GameObject>();

    private readonly List<GameObject> englishObjects =
        new List<GameObject>();


    // =========================================================
    // Awake
    // =========================================================

    private void Awake()
    {
        if (
            Instance != null &&
            Instance != this
        )
        {
            Destroy(gameObject);
            return;
        }


        Instance = this;

        DontDestroyOnLoad(
            gameObject
        );


        SceneManager.sceneLoaded +=
            OnSceneLoaded;
    }


    // =========================================================
    // Start
    // =========================================================

    private void Start()
    {
        SetupLanguageObjects();
    }


    // =========================================================
    // On Destroy
    // =========================================================

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -=
                OnSceneLoaded;
        }
    }


    // =========================================================
    // Scene Loaded
    // =========================================================

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode
    )
    {
        SetupLanguageObjects();
    }


    // =========================================================
    // Setup Language Objects
    // =========================================================

    private void SetupLanguageObjects()
    {
        canvasKR.Clear();
        canvasEN.Clear();


        koreanObjects.Clear();
        englishObjects.Clear();


        GameObject[] roots =
            SceneManager
                .GetActiveScene()
                .GetRootGameObjects();


        foreach (GameObject root in roots)
        {
            FindLanguageObjects(
                root.transform
            );
        }


        UpdateLanguage();
    }


    // =========================================================
    // Find Language Objects
    // =========================================================

    private void FindLanguageObjects(
        Transform parent
    )
    {
        GameObject obj =
            parent.gameObject;


        // -----------------------------------------------------
        // Korean Canvas
        // -----------------------------------------------------

        if (parent.name == "Canvas_KR" || parent.name == "Canvas_EN")
        {
            if (!obj.TryGetComponent(out CanvasGroup group))
                group = obj.AddComponent<CanvasGroup>();

            (parent.name == "Canvas_KR" ? canvasKR : canvasEN).Add(group);
        }

        // -----------------------------------------------------
        // Korean Tag
        // -----------------------------------------------------

        if (obj.CompareTag("kor"))
        {
            koreanObjects.Add(
                obj
            );
        }


        // -----------------------------------------------------
        // English Tag
        // -----------------------------------------------------

        else if (obj.CompareTag("eng"))
        {
            englishObjects.Add(
                obj
            );
        }


        // -----------------------------------------------------
        // Children
        // -----------------------------------------------------

        for (
            int i = 0;
            i < parent.childCount;
            i++
        )
        {
            FindLanguageObjects(
                parent.GetChild(i)
            );
        }
    }


    // =========================================================
    // Update Language
    // =========================================================

    private void UpdateLanguage()
    {
        UpdateCanvas();
        UpdateTaggedObjects();
#if UNITY_WEBGL && !UNITY_EDITOR
        DDaySetWebLanguage(isEnglish ? 1 : 0);
#endif
    }


    // =========================================================
    // Update Canvas
    // =========================================================

    private void UpdateCanvas()
    {
        SetCanvases(isEnglish ? canvasKR : canvasEN, false);
        SetCanvases(isEnglish ? canvasEN : canvasKR, true);
    }

    private static void SetCanvases(List<CanvasGroup> groups, bool visible)
    {
        foreach (CanvasGroup group in groups)
        {
            if (group == null)
                continue;

            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
            group.gameObject.SetActive(visible);
        }
    }

    // =========================================================
    // Update Tagged Objects
    // =========================================================

    private void UpdateTaggedObjects()
    {
        // -----------------------------------------------------
        // Korean Objects
        // -----------------------------------------------------

        foreach (GameObject obj in koreanObjects)
        {
            if (obj == null)
            {
                continue;
            }


            obj.SetActive(
                !isEnglish
            );
        }


        // -----------------------------------------------------
        // English Objects
        // -----------------------------------------------------

        foreach (GameObject obj in englishObjects)
        {
            if (obj == null)
            {
                continue;
            }


            obj.SetActive(
                isEnglish
            );
        }
    }


    // =========================================================
    // Set Korean
    // =========================================================

    public void SetKorean()
    {
        isEnglish = false;

        UpdateLanguage();
    }


    // =========================================================
    // Set English
    // =========================================================

    public void SetEnglish()
    {
        isEnglish = true;

        UpdateLanguage();
    }
}