using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.SceneManagement;

public class ShopPurchaseController : MonoBehaviour
{
    // =========================================================
    // 돈으로 구매하는 아이템
    // =========================================================

    [System.Serializable]
    public class MoneyItem
    {
        [Header("구매 버튼")]
        public Button button;

        [Header("가격")]
        [Tooltip("인덱스 0번 아이템은 다른 스크립트에서 별도로 처리됩니다.")]
        public int price = 100;

        [Header("Hover 안내문")]
        public GameObject canPurchaseNotice;
        public GameObject cannotPurchaseNotice;
    }


    // =========================================================
    // 연료 관련 아이템
    // =========================================================

    [System.Serializable]
    public class FuelItem
    {
        [Header("버튼")]
        public Button button;

        [Header("연료 소모량")]
        public int fuelCost = 10;

        [Header("Hover 안내문")]
        public GameObject canPurchaseNotice;
        public GameObject cannotPurchaseNotice;
    }


    // =========================================================
    // Player 정보 UI
    // =========================================================

    [Header("Player 정보")]
    public TextMeshProUGUI playerStat;
    public TextMeshProUGUI playerStat2;


    // =========================================================
    // 돈으로 구매하는 아이템
    // =========================================================

    [Header("돈으로 구매하는 아이템 6개")]
    [SerializeField]
    private List<MoneyItem> moneyItems = new List<MoneyItem>();


    // =========================================================
    // 인간 파츠 Sold Out
    // =========================================================

    [Header("인간 파츠 Sold Out 표시")]
    [SerializeField] private GameObject humanBodySoldOut;
    [SerializeField] private GameObject humanHeadSoldOut;
    [SerializeField] private GameObject humanHeartSoldOut;


    // =========================================================
    // 연료 아이템
    // =========================================================

    [Header("연료 관련 아이템")]
    [SerializeField]
    private FuelItem fuelItem;


    // =========================================================
    // 구매 효과음
    // =========================================================

    [Header("구매 효과음")]
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip purchaseSfx;

    [Range(0f, 1f)]
    [SerializeField]
    private float purchaseSfxVolume = 1f;


    // =========================================================
    // Start
    // =========================================================

    [SerializeField] private TMP_Text bodyPriceText;
    [SerializeField] private TMP_Text bodyDetailText;

    private void Start()
    {
        ApplyBodyOffer();
        SetupButtons();
        SetupHoverEvents();
        HideAllNotices();
    }


    // =========================================================
    // Update
    // =========================================================

    private void Update()
    {
        // PlayerStatus가 아직 생성되지 않았다면 실행하지 않음
        if (PlayerStatus.Instance == null)
            return;


        // =====================================================
        // 플레이어 현재 정보 표시
        // =====================================================

        string sceneName =
     SceneManager.GetActiveScene().name;

        string statusText;

        if (sceneName.Contains("EN"))
        {
            statusText =
                $"Creta: {PlayerStatus.Instance.money} C  Fuel: {PlayerStatus.Instance.fuel} / 100";
        }
        else
        {
            statusText =
                $"소지금: {PlayerStatus.Instance.money} C  연료: {PlayerStatus.Instance.fuel} / 100";
        }

        if (playerStat != null)
        {
            playerStat.text = statusText;
        }

        if (playerStat2 != null)
        {
            playerStat2.text = statusText;
        }


        // =====================================================
        // 인간 파츠 구매 여부 확인
        // =====================================================

        // -----------------------------------------------------
        // 몸 - moneyItems[3]
        // -----------------------------------------------------

        if (moneyItems.Count > 3)
        {
            bool soldOut = PlayerStatus.Instance.humanBody;

            if (moneyItems[3].button != null)
            {
                moneyItems[3].button.interactable = !soldOut;
            }

            if (humanBodySoldOut != null)
            {
                humanBodySoldOut.SetActive(soldOut);
            }
        }


        // -----------------------------------------------------
        // 머리 - moneyItems[4]
        // -----------------------------------------------------

        if (moneyItems.Count > 4)
        {
            bool soldOut = PlayerStatus.Instance.humanHead;

            if (moneyItems[4].button != null)
            {
                moneyItems[4].button.interactable = !soldOut;
            }

            if (humanHeadSoldOut != null)
            {
                humanHeadSoldOut.SetActive(soldOut);
            }
        }


        // -----------------------------------------------------
        // 심장 - moneyItems[5]
        // -----------------------------------------------------

        if (moneyItems.Count > 5)
        {
            bool soldOut = PlayerStatus.Instance.humanHeart;

            if (moneyItems[5].button != null)
            {
                moneyItems[5].button.interactable = !soldOut;
            }

            if (humanHeartSoldOut != null)
            {
                humanHeartSoldOut.SetActive(soldOut);
            }
        }
    }


    // =========================================================
    // 버튼 자동 연결
    // =========================================================

    private void ApplyBodyOffer()
    {
        var player = PlayerStatus.Instance;
        if (player == null || player.MarketBodyDiscount == 0 || player.humanBody)
            return;

        // The body card, hover check and checkout share this visit's price.
        var body = moneyItems[3];
        int listPrice = body.price;
        body.price -= player.MarketBodyDiscount;
        bodyPriceText.text = $"{body.price} C";
        string grade = player.GetTrustGrade();
        bodyDetailText.text = SceneManager.GetActiveScene().name == "BlackMarket_EN"
            ? $"Trust {grade} offer\n{listPrice} C → {body.price} C"
            : $"신뢰 {grade} 특별가\n{listPrice} C → {body.price} C";
    }

    private void SetupButtons()
    {
        // -----------------------------------------------------
        // 돈으로 구매하는 아이템 버튼
        // -----------------------------------------------------

        for (int i = 0; i < moneyItems.Count; i++)
        {
            int index = i;

            if (moneyItems[index].button != null)
            {
                BindPurchase(moneyItems[index].button, () => TryPurchaseMoneyItem(index));
            }
        }


        // -----------------------------------------------------
        // 연료 아이템 버튼
        // -----------------------------------------------------

        if (fuelItem != null && fuelItem.button != null)
        {
            BindPurchase(fuelItem.button, TryPurchaseFuelItem);
        }
    }


    // =========================================================
    // Hover 이벤트 자동 연결
    // =========================================================

    private void SetupHoverEvents()
    {
        // -----------------------------------------------------
        // 돈으로 구매하는 아이템
        // -----------------------------------------------------

        for (int i = 0; i < moneyItems.Count; i++)
        {
            int index = i;

            if (moneyItems[index].button == null)
                continue;


            EventTrigger trigger =
                moneyItems[index].button.gameObject.GetComponent<EventTrigger>();


            // EventTrigger가 없다면 자동으로 추가
            if (trigger == null)
            {
                trigger =
                    moneyItems[index].button.gameObject.AddComponent<EventTrigger>();
            }


            if (trigger.triggers == null)
            {
                trigger.triggers = new List<EventTrigger.Entry>();
            }


            // =================================================
            // Pointer Enter
            // =================================================

            EventTrigger.Entry enterEntry =
                new EventTrigger.Entry();

            enterEntry.eventID =
                EventTriggerType.PointerEnter;

            enterEntry.callback.AddListener(
                (data) => OnMoneyItemHoverEnter(index)
            );

            trigger.triggers.Add(enterEntry);


            // =================================================
            // Pointer Exit
            // =================================================

            EventTrigger.Entry exitEntry =
                new EventTrigger.Entry();

            exitEntry.eventID =
                EventTriggerType.PointerExit;

            exitEntry.callback.AddListener(
                (data) => OnMoneyItemHoverExit(index)
            );

            trigger.triggers.Add(exitEntry);
        }


        // -----------------------------------------------------
        // 연료 아이템
        // -----------------------------------------------------

        if (fuelItem != null && fuelItem.button != null)
        {
            EventTrigger trigger =
                fuelItem.button.gameObject.GetComponent<EventTrigger>();


            if (trigger == null)
            {
                trigger =
                    fuelItem.button.gameObject.AddComponent<EventTrigger>();
            }


            if (trigger.triggers == null)
            {
                trigger.triggers = new List<EventTrigger.Entry>();
            }


            // =================================================
            // Pointer Enter
            // =================================================

            EventTrigger.Entry enterEntry =
                new EventTrigger.Entry();

            enterEntry.eventID =
                EventTriggerType.PointerEnter;

            enterEntry.callback.AddListener(
                (data) => OnFuelItemHoverEnter()
            );

            trigger.triggers.Add(enterEntry);


            // =================================================
            // Pointer Exit
            // =================================================

            EventTrigger.Entry exitEntry =
                new EventTrigger.Entry();

            exitEntry.eventID =
                EventTriggerType.PointerExit;

            exitEntry.callback.AddListener(
                (data) => OnFuelItemHoverExit()
            );

            trigger.triggers.Add(exitEntry);
        }
    }


    // =========================================================
    // 돈 아이템 구매
    // =========================================================

    // Run the authored result and animation actions only after the transaction succeeds.
    private static void BindPurchase(Button button, System.Func<bool> purchase)
    {
        var onSuccess = button.onClick;
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(() =>
        {
            if (purchase())
                onSuccess.Invoke();
        });
    }

    private bool CanPurchaseMoneyItem(int index)
    {
        var player = PlayerStatus.Instance;
        if (player == null || index < 0 || index >= moneyItems.Count)
            return false;
        if (index == 0)
            return player.money > 0; // The jackpot controller takes the full stake.

        bool owned = (index == 3 && player.humanBody)
            || (index == 4 && player.humanHead)
            || (index == 5 && player.humanHeart);
        return !owned && player.money >= moneyItems[index].price;
    }

    public void PurchaseMoneyItem(int index) => TryPurchaseMoneyItem(index);

    private bool TryPurchaseMoneyItem(int index)
    {
        if (!CanPurchaseMoneyItem(index))
            return false;

        var player = PlayerStatus.Instance;
        if (index != 0 && !player.SpendMoney(moneyItems[index].price))
            return false;

        switch (index)
        {
            case 3: player.ObtainHumanBody(); break;
            case 4: player.ObtainHumanHead(); break;
            case 5: player.ObtainHumanHeart(); break;
        }

        if (index >= 3)
            OnMoneyItemHoverExit(index);
        PlayPurchaseSfx();
        return true;
    }

    private bool CanExchangeFuel()
    {
        return fuelItem != null && PlayerStatus.Instance != null
            && PlayerStatus.Instance.fuel > fuelItem.fuelCost;
    }

    public void PurchaseFuelItem() => TryPurchaseFuelItem();

    private bool TryPurchaseFuelItem()
    {
        if (!CanExchangeFuel())
            return false;

        var player = PlayerStatus.Instance;
        player.AddFuel(-fuelItem.fuelCost);
        player.AddMoney(fuelItem.fuelCost * 2);
        if (fuelItem.canPurchaseNotice != null && fuelItem.canPurchaseNotice.activeSelf)
            OnFuelItemHoverEnter();
        PlayPurchaseSfx();
        return true;
    }

    private void OnMoneyItemHoverEnter(int index)
    {
        if (index < 0 || index >= moneyItems.Count)
            return;


        if (PlayerStatus.Instance == null)
            return;


        MoneyItem item = moneyItems[index];


        bool available = CanPurchaseMoneyItem(index);
        if (item.canPurchaseNotice != null)
            item.canPurchaseNotice.SetActive(available);
        if (item.cannotPurchaseNotice != null)
            item.cannotPurchaseNotice.SetActive(!available);
    }

    private void OnMoneyItemHoverExit(int index)
    {
        if (index < 0 || index >= moneyItems.Count)
            return;


        MoneyItem item = moneyItems[index];


        if (item.canPurchaseNotice != null)
        {
            item.canPurchaseNotice.SetActive(false);
        }

        if (item.cannotPurchaseNotice != null)
        {
            item.cannotPurchaseNotice.SetActive(false);
        }
    }


    // =========================================================
    // 연료 아이템 Hover Enter
    // =========================================================

    private void OnFuelItemHoverEnter()
    {
        if (fuelItem == null)
            return;


        if (PlayerStatus.Instance == null)
            return;


        // -----------------------------------------------------
        // 일단 안내문 전부 숨기기
        // -----------------------------------------------------

        if (fuelItem.canPurchaseNotice != null)
        {
            fuelItem.canPurchaseNotice.SetActive(false);
        }

        if (fuelItem.cannotPurchaseNotice != null)
        {
            fuelItem.cannotPurchaseNotice.SetActive(false);
        }


        // -----------------------------------------------------
        // 연료 보유량 확인
        // -----------------------------------------------------

        if (CanExchangeFuel())
        {
            // 가능
            if (fuelItem.canPurchaseNotice != null)
            {
                fuelItem.canPurchaseNotice.SetActive(true);
            }
        }
        else
        {
            // 불가능
            if (fuelItem.cannotPurchaseNotice != null)
            {
                fuelItem.cannotPurchaseNotice.SetActive(true);
            }
        }
    }


    // =========================================================
    // 연료 아이템 Hover Exit
    // =========================================================

    private void OnFuelItemHoverExit()
    {
        if (fuelItem == null)
            return;


        if (fuelItem.canPurchaseNotice != null)
        {
            fuelItem.canPurchaseNotice.SetActive(false);
        }

        if (fuelItem.cannotPurchaseNotice != null)
        {
            fuelItem.cannotPurchaseNotice.SetActive(false);
        }
    }


    // =========================================================
    // 모든 Hover 안내문 숨기기
    // =========================================================

    private void HideAllNotices()
    {
        foreach (MoneyItem item in moneyItems)
        {
            if (item.canPurchaseNotice != null)
            {
                item.canPurchaseNotice.SetActive(false);
            }

            if (item.cannotPurchaseNotice != null)
            {
                item.cannotPurchaseNotice.SetActive(false);
            }
        }


        if (fuelItem != null)
        {
            if (fuelItem.canPurchaseNotice != null)
            {
                fuelItem.canPurchaseNotice.SetActive(false);
            }

            if (fuelItem.cannotPurchaseNotice != null)
            {
                fuelItem.cannotPurchaseNotice.SetActive(false);
            }
        }
    }


    // =========================================================
    // 구매 효과음 재생
    // =========================================================

    private void PlayPurchaseSfx()
    {
        if (audioSource != null && purchaseSfx != null)
        {
            audioSource.PlayOneShot(
                purchaseSfx,
                purchaseSfxVolume
            );
        }
    }
}