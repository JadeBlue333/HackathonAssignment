using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameDifficulty
{
    Normal = 0,
    Easy = 1
}

public class PlayerStatus : MonoBehaviour
{
    //게임 오버 이후 다시 시작하는 용도로 쓰임
    [System.Serializable]
    public class ProgressSnapshot
    {
        public bool hasData = false;
        public bool isExhibition;
        public GameDifficulty difficulty;

        public string playerId;

        // Date
        public int currentDay;

        // Money
        public int money;
        public int earnings;

        // Fuel
        public int fuel;

        // Trust
        public int trust;
        public int trustChange;

        // Success / Combo / Mistake
        public int successNumber;
        public int comboNumber;
        public int mistakeNumber;
        public int[] mistakeCriteriaCounts;

        // Human Parts
        public bool humanBody;
        public bool humanHead;
        public bool humanHeart;
        public bool isHuman;
        public int checkedHumanPartCount;

        // Skill
        public int fuelRecoveryLevel;
        public int trustRecoveryLevel;
        public int highRiskHighReturnLevel;
        public int workTimeLevel;

        // Time
        public float dayDuration;

        // Tutorial / Notice
        public bool tutorialCompleted;
        public int practiceSamplesCompleted;
        public int d8IntroMotorsInspected;
        public bool fuelLowHintShown;
        public bool moneySkillHintShown;
        public bool humanPartHintShown;
        public bool comboHintShown;
        public bool lowTrustHintShown;
        public int discardWarningIndex;

        // Endings
        public bool ending1Achieved;
        public bool ending2Achieved;
        public bool ending3Achieved;
        public bool ending4Achieved;
        public bool ending5Achieved;

        public string saveDate;
    }


    [Header("Progress Save")]

    [SerializeField]
    private ProgressSnapshot progressSnapshot =
        new ProgressSnapshot();


    public static PlayerStatus Instance
    {
        get;
        private set;
    }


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

        // 플레이어 ID는 최초 Awake에서 딱 한 번 생성
        if (string.IsNullOrEmpty(playerId))
        {
            playerId = Guid.NewGuid().ToString();
        }

        Initialize();
    }


    // =========================================================
    // Initialize
    // =========================================================

    public bool IsExhibition { get; private set; }
    public float ShiftDurationSeconds => IsExhibition ? dayDuration / 2f : dayDuration;
    public float GameMinutesPerSecond => IsExhibition ? 4f : 2f;

    public GameDifficulty Difficulty { get; private set; }

    public int SkillPrice(int regularPrice)
    {
        if (!IsExhibition)
            return regularPrice;

        // Exhibition upgrades cost 60%, rounded up to the next 5 C.
        int priceInFives = Mathf.CeilToInt(regularPrice * 3 / 25f);
        return Mathf.Min(regularPrice, priceInFives * 5);
    }

    public static int StartingCreditsFor(GameDifficulty difficulty) => difficulty == GameDifficulty.Easy ? 15 : 10;
    public static int BaseMistakePenaltyFor(GameDifficulty difficulty) => difficulty == GameDifficulty.Easy ? -3 : -5;
    public int InspectionMistakePenalty => humanHead ? -2 : BaseMistakePenaltyFor(Difficulty);

    private static bool nextGameIsExhibition;
    private static GameDifficulty nextDifficulty;

    public static bool ExhibitionSessionActive => Instance != null ? Instance.IsExhibition : nextGameIsExhibition;

    public static void EndExhibitionSession()
    {
        nextGameIsExhibition = false;
        nextDifficulty = GameDifficulty.Normal;
        if (Instance != null && Instance.IsExhibition)
        {
            Destroy(Instance.gameObject);
            Instance = null;
        }
    }

    public static void PrepareNewGame(bool exhibition, GameDifficulty difficulty = GameDifficulty.Normal)
    {
        nextGameIsExhibition = exhibition;
        nextDifficulty = difficulty;
    }

    private void Initialize()
    {
        IsExhibition = nextGameIsExhibition;
        nextGameIsExhibition = false;
        Difficulty = nextDifficulty;
        nextDifficulty = GameDifficulty.Normal;
        hasStarted = true;


        // =====================================================
        // 기본 상태
        // =====================================================

        currentDay = 9;

        money = StartingCreditsFor(Difficulty);


        fuel = 70;

        trust = 50;


        earnings = 0;

        trustChange = 0;


        successNumber = 0;

        comboNumber = 0;

        ResetDailyMistakes();


        // =====================================================
        // 인간 파츠 초기화
        // =====================================================

        humanBody = false;

        humanHead = false;

        humanHeart = false;

        isHuman = false;

        checkedHumanPartCount = 0;


        // =====================================================
        // 스킬 초기화
        // =====================================================

        fuelRecoveryLevel = 0;

        trustRecoveryLevel = 0;

        highRiskHighReturnLevel = 0;

        workTimeLevel = 0;


        // =====================================================
        // Tutorial / Notice
        // =====================================================

        tutorialCompleted = false;
        PracticeSamplesCompleted = 0;
        D8IntroMotorsInspected = 0;

        fuelLowHintShown = false;

        moneySkillHintShown = false;

        humanPartHintShown = false;

        comboHintShown = false;

        lowTrustHintShown = false;

        discardWarningIndex = 0;


        // =====================================================
        // Ending
        // =====================================================

        ending1Achieved = false;

        ending2Achieved = false;

        ending3Achieved = false;

        ending4Achieved = false;

        ending5Achieved = false;


        // =====================================================
        // 기본 작업 시간 적용
        // =====================================================

        UpdateDayDuration();
    }


    [Header("Inspector에서 수정해도 게임 시작 시 Initialize 값으로 초기화됩니다.")]

    [Header("Player ID")]
    [SerializeField]
    private string playerId;

    public string PlayerId => playerId;

    // =========================================================
    // Date
    // =========================================================

    [Header("Date")]

    public bool hasStarted = false;


    [Range(0, 9)]
    public int currentDay;


    // =========================================================
    // Money
    // =========================================================

    [Header("Money")]

    public int money;

    public int earnings;


    // =========================================================
    // Fuel
    // =========================================================

    [Header("Fuel")]

    [Range(0, 100)]
    public int fuel;

    public const int MaxFuel = 100;
    public const int OvernightFuelCost = 10;
    public const int RefuelAmount = 30;
    public int RefuelPrice => IsExhibition ? 15 : 20;


    // =========================================================
    // Trust
    // =========================================================

    [Header("Trust")]

    [Range(0, 100)]
    public int trust;

    public int trustChange;

    public const int MaxTrust = 100;

    public const int TrustGradeA = 70;

    public const int TrustGradeB = 40;


    // =========================================================
    // Human Parts
    // =========================================================

    [Header("Human Parts")]

    [Tooltip("인간의 몸 파츠 보유 여부")]
    public bool humanBody = false;

    [Tooltip("인간의 머리 파츠 보유 여부")]
    public bool humanHead = false;

    [Tooltip("인간의 심장 파츠 보유 여부")]
    public bool humanHeart = false;

    [Tooltip("인간이 되었는지 여부")]
    public bool isHuman = false;

    [Tooltip("마지막으로 획득 힌트를 확인한 인간 파츠 개수")]
    public int checkedHumanPartCount = 0;


    // =========================================================
    // Skill Tree - Current Levels
    // =========================================================

    [Header("Skill Tree - Current Level")]

    [Tooltip("연료 자동 회복 Lv.0~3")]
    [Range(0, 3)]
    public int fuelRecoveryLevel = 0;

    [Tooltip("신뢰도 자동 회복 Lv.0~3")]
    [Range(0, 3)]
    public int trustRecoveryLevel = 0;

    [Tooltip("하이리스크 하이리턴 Lv.0~1")]
    [Range(0, 1)]
    public int highRiskHighReturnLevel = 0;

    [Tooltip("작업시간 증가 Lv.0~3")]
    [Range(0, 3)]
    public int workTimeLevel = 0;


    // =========================================================
    // Skill Tree - Fuel Recovery
    // =========================================================

    [Header("Skill - Fuel Recovery")]

    [Tooltip("연료 회복 Lv.1 효과")]
    [SerializeField]
    private int fuelRecoveryLv1 = 5;

    [Tooltip("연료 회복 Lv.2 효과")]
    [SerializeField]
    private int fuelRecoveryLv2 = 10;

    [Tooltip("연료 회복 Lv.3 효과")]
    [SerializeField]
    private int fuelRecoveryLv3 = 15;


    // =========================================================
    // Skill Tree - Trust Recovery
    // =========================================================

    [Header("Skill - Trust Recovery")]

    [Tooltip("신뢰 회복 Lv.1 효과")]
    [SerializeField]
    private int trustRecoveryLv1 = 3;

    [Tooltip("신뢰 회복 Lv.2 효과")]
    [SerializeField]
    private int trustRecoveryLv2 = 6;

    [Tooltip("신뢰 회복 Lv.3 효과")]
    [SerializeField]
    private int trustRecoveryLv3 = 10;


    // =========================================================
    // Skill Tree - Work Time
    // =========================================================

    [Header("Skill - Work Time")]

    [Tooltip("기본 하루 실제 플레이 시간. 180초 = 게임 내 09:00 ~ 15:00")]
    [SerializeField]
    private float baseDayDuration = 180f;

    [Tooltip("작업 연장 모듈 1단계당 실제 추가 시간. 15초 = 게임 내 30분")]
    [SerializeField]
    private float workTimeBonusPerLevel = 15f;


    // =========================================================
    // Time
    // =========================================================

    [Header("Time")]

    [Tooltip("현재 적용된 하루 실제 플레이 시간")]
    public float dayDuration = 180f;


    // =========================================================
    // Success / Combo / Mistake
    // =========================================================

    [Header("성공 / 콤보 / 실수")]

    public int successNumber = 0;

    public int comboNumber = 0;

    public int mistakeNumber = 0;
    public DailyInspectionMistakes DailyMistakes { get; } = new DailyInspectionMistakes();

    public void RecordInspectionMistake(System.Collections.Generic.HashSet<InspectionCriterion> criteria)
    {
        mistakeNumber++;
        DailyMistakes.Record(criteria);
    }

    public void ResetDailyMistakes()
    {
        mistakeNumber = 0;
        DailyMistakes.Clear();
    }


    // =========================================================
    // Tutorial / Notice
    // =========================================================

    [Header("Tutorial / Notice")]

    [Tooltip("튜토리얼 완료 여부")]
    public bool tutorialCompleted = false;
    public int PracticeSamplesCompleted { get; private set; }
    public int D8IntroMotorsInspected { get; private set; }

    public void FinishD8IntroMotor()
    {
        if (currentDay == 8 && D8IntroMotorsInspected < 2)
            D8IntroMotorsInspected++;
    }

    public bool NeedsFirstShiftTraining => currentDay == 9 && !tutorialCompleted;

    public void PassPracticeSample()
    {
        if (!NeedsFirstShiftTraining)
            return;

        PracticeSamplesCompleted++;
        if (PracticeSamplesCompleted == 3)
            CompleteTutorial();
    }

    [Tooltip("연료 부족 힌트를 이미 표시했는지 여부")]
    public bool fuelLowHintShown = false;

    [Tooltip("기술 강화 힌트를 이미 표시했는지 여부")]
    public bool moneySkillHintShown = false;

    [Tooltip("인간 파츠 획득 힌트를 이미 표시했는지 여부")]
    public bool humanPartHintShown = false;

    [Tooltip("연속 성공 보너스 힌트를 이미 표시했는지 여부")]
    public bool comboHintShown = false;

    [Tooltip("낮은 신뢰도 힌트를 이미 표시했는지 여부")]
    public bool lowTrustHintShown = false;

    [Tooltip("폐기 실패 알림에서 현재 보여줄 대사 인덱스")]
    public int discardWarningIndex = 0;


    // =========================================================
    // Endings
    // =========================================================

    [Header("Endings")]

    public bool ending1Achieved;

    public bool ending2Achieved;

    public bool ending3Achieved;

    public bool ending4Achieved;

    public bool ending5Achieved;


    // =========================================================
    // Tutorial Functions
    // =========================================================

    public void CompleteTutorial()
    {
        tutorialCompleted = true;

        Debug.Log(
            "튜토리얼 완료"
        );
    }


    // =========================================================
    // Money Functions
    // =========================================================

    public void AddEarnings(int amount)
    {
        if (IsHighRiskHighReturnActive())
        {
            amount *= 2;
        }


        earnings += amount;
    }


    public void ResetEarnings()
    {
        earnings = 0;
    }


    public void ApplyEarnings()
    {
        AddMoney(
            earnings
        );


        ResetEarnings();
    }


    public void AddMoney(int amount)
    {
        money += amount;
    }


    public bool SpendMoney(int amount)
    {
        if (money < amount)
        {
            Debug.Log(
                "돈이 부족합니다."
            );


            return false;
        }


        money -= amount;


        Debug.Log(
            $"{amount} 사용 / 현재 보유 금액: {money}"
        );


        return true;
    }


    // =========================================================
    // Fuel Functions
    // =========================================================

    public void AddFuel(int amount)
    {
        fuel =
            Mathf.Clamp(
                fuel + amount,
                0,
                MaxFuel
            );
    }


    public void ReduceFuel(int amount)
    {
        fuel =
            Mathf.Clamp(
                fuel - amount,
                0,
                MaxFuel
            );
    }


    // =========================================================
    // Trust Functions
    // =========================================================

    public void AddTrust(int amount)
    {
        trust =
            Mathf.Clamp(
                trust + amount,
                0,
                MaxTrust
            );
    }


    public void AddTrustChanges(int amount)
    {
        if (
            IsHighRiskHighReturnActive() &&
            amount < 0
        )
        {
            amount *= 2;
        }


        trustChange += amount;
    }


    public void ResetTrustChanges()
    {
        trustChange = 0;
    }


    public void ApplyTrustChanges()
    {
        if (
            trust + trustChange <=
            MaxTrust
        )
        {
            AddTrust(
                trustChange
            );


            ResetTrustChanges();
        }
        else
        {
            trust =
                MaxTrust;


            ResetTrustChanges();
        }
    }


    public string GetTrustGrade()
    {
        if (trust >= TrustGradeA)
        {
            return "A";
        }


        if (trust >= TrustGradeB)
        {
            return "B";
        }


        return "C";
    }


    // =========================================================
    // Human Parts Functions
    // =========================================================

    public void ObtainHumanHead()
    {
        if (humanHead)
            return;


        humanHead = true;


        Debug.Log(
            "인간 파츠 획득: 머리"
        );


        RefreshHumanPartUI();
    }


    public void ObtainHumanBody()
    {
        if (humanBody)
            return;


        humanBody = true;


        Debug.Log(
            "인간 파츠 획득: 몸"
        );


        RefreshHumanPartUI();
    }


    public void ObtainHumanHeart()
    {
        if (humanHeart)
            return;


        humanHeart = true;


        Debug.Log(
            "인간 파츠 획득: 심장"
        );


        RefreshHumanPartUI();
    }


    private void RefreshHumanPartUI()
    {
        if (
            HumanPartInventoryUI.Instance != null
        )
        {
            HumanPartInventoryUI.Instance
                .RefreshAll();
        }
    }


    public bool HasAllHumanParts()
    {
        return
            humanBody &&
            humanHead &&
            humanHeart;
    }


    // =========================================================
    // Human Part Count
    // =========================================================

    public int GetHumanPartCount()
    {
        int count =
            0;


        if (humanHead)
        {
            count++;
        }


        if (humanBody)
        {
            count++;
        }


        if (humanHeart)
        {
            count++;
        }


        return count;
    }


    // =========================================================
    // Skill - Fuel Recovery
    // =========================================================

    public int GetFuelRecoveryAmount()
    {
        switch (fuelRecoveryLevel)
        {
            case 1:

                return fuelRecoveryLv1;


            case 2:

                return fuelRecoveryLv2;


            case 3:

                return fuelRecoveryLv3;


            default:

                return 0;
        }
    }


    // =========================================================
    // Skill - Trust Recovery
    // =========================================================

    public int GetTrustRecoveryAmount()
    {
        switch (trustRecoveryLevel)
        {
            case 1:

                return trustRecoveryLv1;


            case 2:

                return trustRecoveryLv2;


            case 3:

                return trustRecoveryLv3;


            default:

                return 0;
        }
    }


    // =========================================================
    // Skill - High Risk High Return
    // =========================================================

    public bool IsHighRiskHighReturnActive()
    {
        return
            highRiskHighReturnLevel >= 1;
    }


    // =========================================================
    // Skill - Work Time
    // =========================================================

    private void UpdateDayDuration()
    {
        dayDuration =
            baseDayDuration +
            (
                workTimeLevel *
                workTimeBonusPerLevel
            );
    }


    public int GetWorkEndTimeMinutes()
    {
        int baseEndMinutes =
            15 * 60;


        int bonusMinutes =
            workTimeLevel * 30;


        return
            baseEndMinutes +
            bonusMinutes;
    }


    public int GetWorkEndHour()
    {
        return
            GetWorkEndTimeMinutes() /
            60;
    }


    public int GetWorkEndMinute()
    {
        return
            GetWorkEndTimeMinutes() %
            60;
    }


    // =========================================================
    // Day Start
    // =========================================================

    public void StartDay()
    {
        // =====================================================
        // 연료 자동 회복
        // =====================================================

        int fuelRecovery =
            GetFuelRecoveryAmount();


        if (fuelRecovery > 0)
        {
            AddFuel(
                fuelRecovery
            );


            Debug.Log(
                $"스킬 효과 - 연료 +{fuelRecovery}"
            );
        }


        // =====================================================
        // 인간 심장 효과
        //
        // 보유 시 하루 시작 콤보 3
        // =====================================================

        if (humanHeart)
        {
            comboNumber = 3;
        }
        else
        {
            comboNumber = 0;
        }


        // =====================================================
        // 신뢰도 자동 회복
        // =====================================================

        int trustRecovery =
            GetTrustRecoveryAmount();


        if (trustRecovery > 0)
        {
            AddTrust(
                trustRecovery
            );


            Debug.Log(
                $"스킬 효과 - 신뢰도 +{trustRecovery} / " +
                $"현재 신뢰도 {trust}"
            );
        }


        // =====================================================
        // 작업시간 재계산
        // =====================================================

        UpdateDayDuration();


        Debug.Log(
            $"Day Start / 실제 작업시간 {ShiftDurationSeconds}초 / " +
            $"게임 종료시각 " +
            $"{GetWorkEndHour():00}:" +
            $"{GetWorkEndMinute():00}"
        );
    }


    // =========================================================
    // Day
    // =========================================================

    public void ActivateHumanFormIfComplete()
    {
        if (isHuman || !HasAllHumanParts())
            return;

        isHuman = true;
        Debug.Log("모든 인간 파츠를 보유했습니다. 인간 상태가 활성화됩니다.");
    }

    public void NextDay()
    {
        ActivateHumanFormIfComplete();

        // =====================================================
        // 기본 연료 10 소모
        // =====================================================

        ReduceFuel(OvernightFuelCost);


        // =====================================================
        // 일일 통계 초기화
        // =====================================================

        ResetDailyMistakes();

        comboNumber = 0;

        successNumber = 0;


        // =====================================================
        // 다음 날짜
        // =====================================================

        if (currentDay == 9)
            D8IntroMotorsInspected = 0;

        if (currentDay > 0)
        {
            currentDay--;


            Debug.Log(
                $"다음 날! 현재 날짜 : D-{currentDay}"
            );
        }
        else
        {
            currentDay = 9;

            Debug.Log(
                "1회차 플레이가 끝났습니다. 날짜만 초기화시킵니다."
            );
        }
    }


    // =========================================================
    // Skill Purchase - Fuel Recovery
    // =========================================================

    public bool PurchaseFuelRecovery(int cost)
    {
        if (fuelRecoveryLevel >= 3)
        {
            Debug.Log(
                "연료 회복 스킬은 최대 레벨입니다."
            );


            return false;
        }


        if (!SpendMoney(cost))
            return false;


        fuelRecoveryLevel++;


        Debug.Log(
            $"연료 자동회복 Lv.{fuelRecoveryLevel} 구매"
        );


        return true;
    }


    // =========================================================
    // Skill Purchase - Trust Recovery
    // =========================================================

    public bool PurchaseTrustRecovery(int cost)
    {
        if (trustRecoveryLevel >= 3)
        {
            Debug.Log(
                "신뢰 회복 스킬은 최대 레벨입니다."
            );


            return false;
        }


        if (!SpendMoney(cost))
            return false;


        trustRecoveryLevel++;


        Debug.Log(
            $"신뢰 자동회복 Lv.{trustRecoveryLevel} 구매"
        );


        return true;
    }


    // =========================================================
    // Skill Purchase - High Risk High Return
    // =========================================================

    public bool PurchaseHighRiskHighReturn(
        int cost
    )
    {
        if (
            highRiskHighReturnLevel >=
            1
        )
        {
            Debug.Log(
                "하이리스크 하이리턴 스킬을 이미 구매했습니다."
            );


            return false;
        }


        if (!SpendMoney(cost))
            return false;


        highRiskHighReturnLevel =
            1;


        Debug.Log(
            "하이리스크 하이리턴 구매"
        );


        return true;
    }


    // =========================================================
    // Skill Purchase - Work Time
    // =========================================================

    public bool PurchaseWorkTime(int cost)
    {
        if (workTimeLevel >= 3)
        {
            Debug.Log(
                "작업시간 증가 스킬은 최대 레벨입니다."
            );


            return false;
        }


        if (!SpendMoney(cost))
            return false;


        workTimeLevel++;


        UpdateDayDuration();


        Debug.Log(
            $"작업시간 증가 Lv.{workTimeLevel} 구매 / " +
            $"실제 작업시간 {ShiftDurationSeconds}초 / " +
            $"종료시각 " +
            $"{GetWorkEndHour():00}:" +
            $"{GetWorkEndMinute():00}"
        );


        return true;
    }


    // =========================================================
    // Save Progress Snapshot
    // =========================================================

    public void SaveProgressSnapshot()
    {
        if (progressSnapshot == null)
        {
            progressSnapshot =
                new ProgressSnapshot();
        }

        progressSnapshot.playerId = playerId;

        // Date
        progressSnapshot.isExhibition = IsExhibition;
        progressSnapshot.difficulty = Difficulty;
        progressSnapshot.currentDay =
            currentDay;


        // Money
        progressSnapshot.money =
            money;

        progressSnapshot.earnings =
            earnings;


        // Fuel
        progressSnapshot.fuel =
            Mathf.Clamp(
                fuel,
                0,
                MaxFuel
            );


        // Trust
        trust =
            Mathf.Clamp(
                trust,
                0,
                MaxTrust
            );


        progressSnapshot.trust =
            trust;

        progressSnapshot.trustChange =
            trustChange;


        // Success / Combo / Mistake
        progressSnapshot.successNumber =
            successNumber;

        progressSnapshot.comboNumber =
            comboNumber;

        progressSnapshot.mistakeNumber =
            mistakeNumber;

        // Combo / Mistake
        progressSnapshot.successNumber = successNumber;
        progressSnapshot.comboNumber = comboNumber;
        progressSnapshot.mistakeNumber = mistakeNumber;
        progressSnapshot.mistakeCriteriaCounts = DailyMistakes.Capture();

        // Human Parts
        progressSnapshot.humanBody =
            humanBody;

        progressSnapshot.humanHead =
            humanHead;

        progressSnapshot.humanHeart =
            humanHeart;

        progressSnapshot.isHuman =
            isHuman;

        progressSnapshot.checkedHumanPartCount =
            checkedHumanPartCount;


        // Skill
        progressSnapshot.fuelRecoveryLevel =
            fuelRecoveryLevel;

        progressSnapshot.trustRecoveryLevel =
            trustRecoveryLevel;

        progressSnapshot.highRiskHighReturnLevel =
            highRiskHighReturnLevel;

        progressSnapshot.workTimeLevel =
            workTimeLevel;


        // Time
        progressSnapshot.dayDuration =
            dayDuration;


        // Tutorial / Notice
        progressSnapshot.tutorialCompleted =
            tutorialCompleted;
        progressSnapshot.practiceSamplesCompleted = PracticeSamplesCompleted;
        progressSnapshot.d8IntroMotorsInspected = D8IntroMotorsInspected;

        progressSnapshot.fuelLowHintShown =
            fuelLowHintShown;

        progressSnapshot.moneySkillHintShown =
            moneySkillHintShown;

        progressSnapshot.humanPartHintShown =
            humanPartHintShown;

        progressSnapshot.comboHintShown =
            comboHintShown;

        progressSnapshot.lowTrustHintShown =
            lowTrustHintShown;

        progressSnapshot.discardWarningIndex =
            discardWarningIndex;


        // Endings
        progressSnapshot.ending1Achieved =
            ending1Achieved;

        progressSnapshot.ending2Achieved =
            ending2Achieved;

        progressSnapshot.ending3Achieved =
            ending3Achieved;

        progressSnapshot.ending4Achieved =
            ending4Achieved;

        progressSnapshot.ending5Achieved =
            ending5Achieved;


        // Save Complete
        progressSnapshot.hasData =
            true;

        progressSnapshot.saveDate =
            System.DateTime.Now.ToString("yyyy-MM-dd\nHH:mm");

        Debug.Log(
            $"Progress Snapshot 저장 완료 / " +
            $"D-{currentDay} / " +
            $"Money:{money} / " +
            $"Fuel:{fuel} / " +
            $"Trust:{trust} / " +
            $"TutorialCompleted:{tutorialCompleted} / " +
            $"DiscardNoticeIndex:{discardWarningIndex}"
        );
    }


    // =========================================================
    // Load Progress Snapshot
    // =========================================================

    public bool LoadProgressSnapshot()
    {
        if (
            progressSnapshot == null ||
            !progressSnapshot.hasData
        )
        {
            Debug.LogWarning(
                "불러올 Progress Snapshot이 없습니다."
            );


            return false;
        }

        // 같은 플레이 기록에서는 이전 슬롯으로 돌아가도 발견한 엔딩을 유지합니다.
        bool samePlayer = !string.IsNullOrEmpty(playerId) && playerId == progressSnapshot.playerId;
        ending1Achieved = progressSnapshot.ending1Achieved || (samePlayer && ending1Achieved);
        ending2Achieved = progressSnapshot.ending2Achieved || (samePlayer && ending2Achieved);
        ending3Achieved = progressSnapshot.ending3Achieved || (samePlayer && ending3Achieved);
        ending4Achieved = progressSnapshot.ending4Achieved || (samePlayer && ending4Achieved);
        ending5Achieved = progressSnapshot.ending5Achieved || (samePlayer && ending5Achieved);

        playerId =
            progressSnapshot.playerId;

        // Date
        IsExhibition = progressSnapshot.isExhibition;
        Difficulty = progressSnapshot.difficulty;
        currentDay =
            progressSnapshot.currentDay;


        // Money
        money =
            progressSnapshot.money;

        earnings =
            progressSnapshot.earnings;


        // Fuel
        fuel =
            Mathf.Clamp(
                progressSnapshot.fuel,
                0,
                MaxFuel
            );


        // Trust
        trust =
            Mathf.Clamp(
                progressSnapshot.trust,
                0,
                MaxTrust
            );

        trustChange =
            progressSnapshot.trustChange;


        // Success / Combo / Mistake
        successNumber =
            progressSnapshot.successNumber;

        successNumber =
            progressSnapshot.successNumber;

        comboNumber =
            progressSnapshot.comboNumber;

        mistakeNumber =
            progressSnapshot.mistakeNumber;
        DailyMistakes.Restore(progressSnapshot.mistakeCriteriaCounts);


        // Human Parts
        humanBody =
            progressSnapshot.humanBody;

        humanHead =
            progressSnapshot.humanHead;

        humanHeart =
            progressSnapshot.humanHeart;

        isHuman =
            progressSnapshot.isHuman;

        checkedHumanPartCount =
            progressSnapshot.checkedHumanPartCount;


        // Skill
        fuelRecoveryLevel =
            progressSnapshot.fuelRecoveryLevel;

        trustRecoveryLevel =
            progressSnapshot.trustRecoveryLevel;

        highRiskHighReturnLevel =
            progressSnapshot.highRiskHighReturnLevel;

        workTimeLevel =
            progressSnapshot.workTimeLevel;

        // Time
        dayDuration =
            progressSnapshot.dayDuration;


        // Tutorial / Notice
        tutorialCompleted =
            progressSnapshot.tutorialCompleted;
        D8IntroMotorsInspected = Mathf.Clamp(progressSnapshot.d8IntroMotorsInspected, 0, 2);
        PracticeSamplesCompleted = tutorialCompleted ? 3 : Mathf.Clamp(progressSnapshot.practiceSamplesCompleted, 0, 2);

        fuelLowHintShown =
            progressSnapshot.fuelLowHintShown;

        moneySkillHintShown =
            progressSnapshot.moneySkillHintShown;

        humanPartHintShown =
            progressSnapshot.humanPartHintShown;

        comboHintShown =
            progressSnapshot.comboHintShown;

        lowTrustHintShown =
            progressSnapshot.lowTrustHintShown;

        discardWarningIndex =
            Mathf.Max(
                0,
                progressSnapshot.discardWarningIndex
            );


        Debug.Log(
            $"Progress Snapshot 불러오기 완료 / " +
            $"D-{currentDay} / " +
            $"Money:{money} / " +
            $"Fuel:{fuel} / " +
            $"Trust:{trust} / " +
            $"TutorialCompleted:{tutorialCompleted} / " +
            $"DiscardNoticeIndex:{discardWarningIndex}"
        );


        return true;
    }


    // =========================================================
    // Snapshot Day Check
    // =========================================================

    /*
    public bool IsProgressSnapshotDifferentDay()
    {
        if (
            progressSnapshot == null ||
            !progressSnapshot.hasData
        )
        {
            return true;
        }


        return
            currentDay !=
            progressSnapshot.currentDay;
    }
    */

    public ProgressSnapshot GetProgressSnapshot()
    {
        return progressSnapshot;
    }

    public void SetProgressSnapshot(ProgressSnapshot data)
    {
        progressSnapshot = data;
    }
}