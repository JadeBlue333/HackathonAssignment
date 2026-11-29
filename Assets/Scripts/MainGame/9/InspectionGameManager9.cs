using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using TMPro;

public class InspectionGameManager9 : MonoBehaviour
{
    [Header("Manager")]
    [SerializeField] private BoxMatchManager boxMatchManager;
    [SerializeField] private MotorMatchManager9 motorMatchManager;


    // =========================================================
    // Box / Motor
    // =========================================================

    [Header("Box / Motor")]
    public GameObject boxButtons;
    public GameObject motorButtons;


    // =========================================================
    // Wrong Answer UI
    // =========================================================

    [Header("Wrong Answer UI")]

    [Tooltip("오답 사유를 표시할 UI")]
    [SerializeField]
    private GameObject wrongReasonUI;

    [Tooltip("오답 사유 텍스트")]
    [SerializeField]
    private TMP_Text wrongReasonText;

    [Tooltip("오답 사유를 표시할 시간")]
    [SerializeField]
    private float wrongReasonDuration = 2f;

    [Tooltip("오답 사유가 사라질 때 페이드아웃되는 시간")]
    [SerializeField]
    private float wrongReasonFadeOutDuration = 0.5f;

    private CanvasGroup wrongReasonCanvasGroup;


    // =========================================================
    // Reward
    // =========================================================

    [Header("Reward")]

    [SerializeField] private int unopenedReward = 3;
    [SerializeField] private int aReward = 2;
    [SerializeField] private int bReward = 1;
    [SerializeField] private int cReward = 1;
    [SerializeField] private int discardReward = 0;


    // =========================================================
    // Penalty
    // =========================================================

    [Header("Penalty")]

    [SerializeField] private int trustPenalty = 5;
    [SerializeField] private int fuelCost = 2;


    // =========================================================
    // Combo
    // =========================================================

    [Header("Combo")]

    [Tooltip("이 콤보 이상부터 정답 시 신뢰도 보너스")]
    [SerializeField]
    private int trustComboThreshold = 3;

    [Tooltip("콤보 보너스로 얻는 신뢰도")]
    [SerializeField]
    private int comboTrustReward = 2;


    // =========================================================
    // Fail Effect
    // =========================================================

    [Header("Fail Effect")]

    [SerializeField]
    private InspectionFailEffect failEffect;


    // =========================================================
    // Discard Warning Notice
    // =========================================================

    [Header("Discard Warning Notice")]

    [SerializeField]
    private DiscardWarningNotice discardWarningNotice;


    // =========================================================
    // Sound
    // =========================================================

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;


    [Header("Spawn Box SFX")]
    [SerializeField] private AudioClip spawnBoxSfx;

    [Range(0f, 1f)]
    [SerializeField] private float spawnBoxVolume = 1f;


    [Header("Open Box SFX")]
    [SerializeField] private AudioClip openBoxSfx;

    [Range(0f, 1f)]
    [SerializeField] private float openBoxVolume = 1f;


    [Header("Correct SFX")]
    [SerializeField] private AudioClip correctSfx;

    [Range(0f, 1f)]
    [SerializeField] private float correctVolume = 1f;


    [Header("Wrong SFX")]
    [SerializeField] private AudioClip wrongSfx;

    [Range(0f, 1f)]
    [SerializeField] private float wrongVolume = 1f;


    // =========================================================
    // Runtime
    // =========================================================

    // 미개봉 박스를 잘못 열었는지
    [Header("First shift")]
    [SerializeField] private TMP_Text firstShiftPrompt;
    private bool guidedShift;
    private Coroutine promptTimeout;
    private bool Practicing => PlayerStatus.Instance.NeedsFirstShiftTraining;

    private bool openedWrongBox = false;

    private InspectionResult currentAnswer;

    private readonly HashSet<InspectionCriterion> currentCriteria = new HashSet<InspectionCriterion>();
    private string currentWrongReason = "";

    private Coroutine wrongReasonCoroutine;
    public bool FirstPaidResultShown => PlayerStatus.Instance != null
        && PlayerStatus.Instance.successNumber + PlayerStatus.Instance.mistakeNumber > 0
        && wrongReasonCoroutine == null;


    // =========================================================
    // Combo / Statistics
    // =========================================================

    private int correctCount = 0;
    private int wrongCount = 0;

    private int comboCount = 0;


    // =========================================================
    // Start
    // =========================================================

    private IEnumerator Start()
    {
        boxButtons.SetActive(false);
        motorButtons.SetActive(false);
        SetPromptVisible(false);

        if (wrongReasonUI != null)
        {
            wrongReasonCanvasGroup =
                wrongReasonUI.GetComponent<CanvasGroup>();


            if (wrongReasonCanvasGroup == null)
            {
                wrongReasonCanvasGroup =
                    wrongReasonUI.AddComponent<CanvasGroup>();
            }


            wrongReasonCanvasGroup.alpha =
                1f;


            wrongReasonUI.SetActive(
                false
            );
        }


        yield return new WaitUntil(
            () =>
                boxMatchManager.IsReady &&
                motorMatchManager.IsReady
        );


        guidedShift = Practicing;
        comboCount = PlayerStatus.Instance.comboNumber;


        GenerateQuestion();
    }


    // =========================================================
    // Update
    // =========================================================

    private void Update()
    {
        if (Keyboard.current == null)
            return;


        // =====================================================
        // 팝업이 떠 있는 동안 검수 단축키 입력 차단
        // =====================================================

        if (
            PopupManager.Instance != null &&
            PopupManager.Instance.HasOpenPopup()
        )
        {
            return;
        }


        // =====================================================
        // Box 선택 단계
        // 1 = 미개봉
        // 2 = 개봉
        // =====================================================

        if (
            boxButtons != null &&
            boxButtons.activeSelf
        )
        {
            if (
                Keyboard.current
                    .digit1Key
                    .wasPressedThisFrame
            )
            {
                SelectUnopened();
            }

            else if (
                Keyboard.current
                    .digit2Key
                    .wasPressedThisFrame
            )
            {
                SelectOpened();
            }


            return;
        }


        // =====================================================
        // Motor 선택 단계
        // 1 = A
        // 2 = B
        // 3 = C
        // 4 = 폐기
        // =====================================================

        if (
            motorButtons != null &&
            motorButtons.activeSelf
        )
        {
            if (
                Keyboard.current
                    .digit1Key
                    .wasPressedThisFrame
            )
            {
                SelectA();
            }

            else if (
                Keyboard.current
                    .digit2Key
                    .wasPressedThisFrame
            )
            {
                SelectB();
            }

            else if (
                Keyboard.current
                    .digit3Key
                    .wasPressedThisFrame
            )
            {
                SelectC();
            }

            else if (
                Keyboard.current
                    .digit4Key
                    .wasPressedThisFrame
            )
            {
                SelectDiscard();
            }
        }
    }


    // =========================================================
    // Language
    // =========================================================

    private bool IsEnglish()
    {
        return
            LanguageManager.Instance != null &&
            LanguageManager.Instance.isEnglish;
    }


    // =========================================================
    // Sound
    // =========================================================

    private void PlaySfx(
        AudioClip clip,
        float volume
    )
    {
        if (
            audioSource == null ||
            clip == null
        )
        {
            return;
        }


        audioSource.PlayOneShot(
            clip,
            volume
        );
    }


    // =========================================================
    // Wrong Reason
    // =========================================================

    public void SetCurrentWrongReason(
        string reason
    )
    {
        currentCriteria.Clear();
        currentWrongReason =
            reason;
    }


    public void AddCurrentWrongReason(
        string reason
    )
    {
        if (string.IsNullOrEmpty(reason))
            return;


        if (string.IsNullOrEmpty(currentWrongReason))
        {
            currentWrongReason =
                reason;
        }
        else
        {
            currentWrongReason +=
                "\n" +
                reason;
        }
    }


    private void ClearCurrentWrongReason()
    {
        currentCriteria.Clear();
        currentWrongReason =
            "";
    }


    // =========================================================
    // Box Wrong Reason
    // =========================================================

    private void SetBoxWrongReasons()
    {
        ClearCurrentWrongReason();


        bool isEnglish =
            IsEnglish();


        // =====================================================
        // 박스 손상
        // =====================================================

        if (boxMatchManager.CurrentBoxDamaged)
        {
            AddCurrentWrongReason(
                isEnglish
                    ? "The box is damaged."
                    : "박스가 손상되어 있습니다."
            );
            currentCriteria.Add(InspectionCriterion.BoxDamage);
        }


        // =====================================================
        // 테이프 개봉 흔적
        // =====================================================

        if (boxMatchManager.CurrentTapeOpened)
        {
            AddCurrentWrongReason(
                isEnglish
                    ? "The tape shows signs of opening."
                    : "테이프에 개봉 흔적이 있습니다."
            );
            currentCriteria.Add(InspectionCriterion.TapeSeal);
        }


        // =====================================================
        // 정상 박스 + 정상 테이프
        // =====================================================

        if (
            !boxMatchManager.CurrentBoxDamaged &&
            !boxMatchManager.CurrentTapeOpened
        )
        {
            AddCurrentWrongReason(
                isEnglish
                    ? "The box and tape show no signs of opening."
                    : "박스와 테이프에 개봉 흔적이 없습니다."
            );
            currentCriteria.Add(InspectionCriterion.SealedBox);
        }
    }


    // =========================================================
    // Motor Wrong Reason
    // =========================================================

    private void SetMotorWrongReasons()
    {
        ClearCurrentWrongReason();


        bool isEnglish =
            IsEnglish();


        // =====================================================
        // Day9
        //
        // 프로펠러 색상만 검사
        //
        // 색 같음 → A
        // 색 다름 → B
        // =====================================================

        if (motorMatchManager.CurrentSameColor)
        {
            SetCurrentWrongReason(
                isEnglish
                    ? "The front and rear propeller colors match."
                    : "프로펠러 앞뒤 색상이 일치합니다."
            );
            currentCriteria.Add(InspectionCriterion.PropellerColor);
        }
        else
        {
            SetCurrentWrongReason(
                isEnglish
                    ? "The front and rear propeller colors do not match."
                    : "프로펠러 앞뒤 색상이 일치하지 않습니다."
            );
            currentCriteria.Add(InspectionCriterion.PropellerColor);
        }
    }


    // =========================================================
    // Wrong Reason UI
    // =========================================================

    private void ShowWrongReason(
        string reason
    )
    {
        if (wrongReasonText != null)
        {
            wrongReasonText.text =
                reason;
        }


        if (wrongReasonUI == null)
            return;


        if (wrongReasonCoroutine != null)
        {
            StopCoroutine(
                wrongReasonCoroutine
            );
        }


        wrongReasonCoroutine =
            StartCoroutine(
                ShowWrongReasonRoutine()
            );
    }


    private IEnumerator ShowWrongReasonRoutine()
    {
        wrongReasonUI.SetActive(
            true
        );


        if (wrongReasonCanvasGroup != null)
        {
            wrongReasonCanvasGroup.alpha =
                1f;
        }


        // =====================================================
        // 일반 표시 시간
        // =====================================================

        yield return new WaitForSecondsRealtime(
            wrongReasonDuration
        );


        // =====================================================
        // Fade Out
        // =====================================================

        if (
            wrongReasonCanvasGroup != null &&
            wrongReasonFadeOutDuration > 0f
        )
        {
            float elapsed =
                0f;


            while (
                elapsed <
                wrongReasonFadeOutDuration
            )
            {
                elapsed +=
                    Time.unscaledDeltaTime;


                float t =
                    Mathf.Clamp01(
                        elapsed /
                        wrongReasonFadeOutDuration
                    );


                wrongReasonCanvasGroup.alpha =
                    Mathf.Lerp(
                        1f,
                        0f,
                        t
                    );


                yield return null;
            }


            wrongReasonCanvasGroup.alpha =
                0f;
        }


        wrongReasonUI.SetActive(
            false
        );


        if (wrongReasonCanvasGroup != null)
        {
            wrongReasonCanvasGroup.alpha =
                1f;
        }


        wrongReasonCoroutine =
            null;
    }


    // =========================================================
    // Generate Question
    // =========================================================

    private void GenerateQuestion()
    {
        openedWrongBox =
            false;


        ClearCurrentWrongReason();


        if (Practicing)
        {
            int sample = PlayerStatus.Instance.PracticeSamplesCompleted;
            switch (sample)
            {
                case 0:
                    currentAnswer = boxMatchManager.CreatePracticeBox("tape_close_2");
                    PracticeHint("파란 테이프는 뚜껑 이음선을 따라 붙어요. 그 위의 검은 띠는 괜찮아요.\n" + InspectionControls.UnopenedKr,
                        "Blue tape seals the lid seam. A black strip on top is fine.\n" + InspectionControls.UnopenedEn);
                    break;
                case 1:
                    currentAnswer = boxMatchManager.CreatePracticeBox("tape_open_6");
                    PracticeHint("상자를 돌려 옆면을 보세요. 파란 테이프가 검은 띠를 덮었으면 다시 봉인한 상자예요.\n" + InspectionControls.OpenedKr,
                        "Turn the box. On the side, blue tape covers the black strip: the box was resealed.\n" + InspectionControls.OpenedEn);
                    break;
                default:
                    currentAnswer = boxMatchManager.CreatePracticeBox("tape_close_1", damagedBox: true);
                    PracticeHint("얼룩도 박스 훼손에 해당해요. 봉인이 온전해도 훼손된 박스는 열어 보세요.\n" + InspectionControls.OpenedKr,
                        "Stains count as box damage. Open a damaged box even if the seal is intact.\n" + InspectionControls.OpenedEn);
                    break;
            }
        }
        else
        {
            currentAnswer = boxMatchManager.CreateNextMatch();
        }


        // 현재 박스 상태 저장
        SetBoxWrongReasons();


        PlaySfx(
            spawnBoxSfx,
            spawnBoxVolume
        );


        StartCoroutine(
            NextQuestionDelay()
        );


        Debug.Log(
            "=========================="
        );

        Debug.Log(
            "새 문제 생성"
        );

        Debug.Log(
            $"정답 : {currentAnswer}"
        );
    }


    private IEnumerator NextQuestionDelay()
    {
        yield return new WaitForSeconds(
            0.5f
        );


        if (boxButtons != null)
        {
            boxButtons.SetActive(
                true
            );
        }
    }


    // =========================================================
    // Box Selection
    // =========================================================

    public void SelectUnopened()
    {
        if (!boxButtons.activeInHierarchy)
            return;

        if (Practicing && currentAnswer != InspectionResult.Unopened)
        {
            if (PlayerStatus.Instance.PracticeSamplesCompleted == 1)
                PracticeHint("테이프가 겹친 곳을 보세요. 파란 봉인 아래로 검은 띠가 들어가요.\n" + InspectionControls.OpenedKr,
                    "Look at the overlap. The black strip goes under the blue seal.\n" + InspectionControls.OpenedEn);
            else
                PracticeHint("박스를 돌려 겉면의 얼룩을 찾아보세요. 박스가 훼손됐으니 안쪽도 검수해야 해요.\n" + InspectionControls.OpenedKr,
                    "Turn the box and find the stain. The packaging is damaged, so inspect the contents.\n" + InspectionControls.OpenedEn);
            return;
        }

        boxButtons.SetActive(false);
        if (Practicing)
            PassSample();
        else
            CheckAnswer(InspectionResult.Unopened);
    }

    public void SelectOpened()
    {
        if (!boxButtons.activeInHierarchy)
            return;

        if (Practicing && currentAnswer == InspectionResult.Unopened)
        {
            PracticeHint("박스가 깨끗하고 검은 띠도 파란 봉인 위에 있어요.\n" + InspectionControls.UnopenedKr,
                "The box is clean and the black strip lies on top of the blue seal.\n" + InspectionControls.UnopenedEn);
            return;
        }

        PlaySfx(
            openBoxSfx,
            openBoxVolume
        );


        if (boxButtons != null)
        {
            boxButtons.SetActive(
                false
            );
        }


        // =====================================================
        // 미개봉 박스를 잘못 열었는지 기록
        // =====================================================

        openedWrongBox =
            currentAnswer ==
            InspectionResult.Unopened;


        if (openedWrongBox)
        {
            SetCurrentWrongReason(
                IsEnglish()
                    ? "You opened an unopened product."
                    : "미개봉 제품을 개봉했습니다."
            );
            currentCriteria.Add(InspectionCriterion.SealedBox);
        }


        // =====================================================
        // 박스 제거
        // =====================================================

        boxMatchManager
            .RemoveCurrentMatch();


        // =====================================================
        // 모터 생성
        // =====================================================

        if (Practicing)
        {
            bool matching = PlayerStatus.Instance.PracticeSamplesCompleted == 1;
            currentAnswer = motorMatchManager.CreatePracticeMotor(matching);
            if (matching)
                PracticeHint("모터를 뒤집어 색을 비교하세요. 불량 0개는 A, 1개는 B, 2개 이상은 C예요.\n" + InspectionControls.GradeKr,
                    "Flip the motor and compare colors. Grade by defects: 0 = A, 1 = B, 2+ = C.\n" + InspectionControls.GradeEn);
            else
                PracticeHint("앞뒤 색을 비교하세요. 키보드 [SPACE]를 누르거나 우측 상단 ‘메뉴얼 확인’을 클릭하세요.\n" + InspectionControls.GradeKr,
                    "Compare both sides. Press [SPACE] or click View Manual at the top right.\n" + InspectionControls.GradeEn);
        }
        else
        {
            currentAnswer = motorMatchManager.CreateNextMatch();
        }


        // =====================================================
        // 모터 오답 사유 준비
        //
        // 미개봉 제품을 잘못 개봉한 경우에는
        // "미개봉 제품을 개봉했습니다." 유지
        // =====================================================

        if (!openedWrongBox)
        {
            SetMotorWrongReasons();
        }


        Debug.Log(
            $"박스 개봉 완료 / 잘못 연 박스: {openedWrongBox}"
        );


        Debug.Log(
            $"내부 정답: {currentAnswer}"
        );


        // =====================================================
        // 모터 선택 가능
        // =====================================================

        if (motorButtons != null)
        {
            motorButtons.SetActive(
                true
            );
        }
    }


    // =========================================================
    // Motor Selection
    // =========================================================

    public void SelectA() => SelectMotor(InspectionResult.A);
    public void SelectB() => SelectMotor(InspectionResult.B);
    public void SelectC() => SelectMotor(InspectionResult.C);
    public void SelectDiscard() => SelectMotor(InspectionResult.Discard);

    private void SelectMotor(InspectionResult answer)
    {
        if (!motorButtons.activeInHierarchy)
            return;

        if (Practicing && answer != currentAnswer)
        {
            PracticeHint("모터를 뒤집어 다시 보세요. 앞뒤 색이 다르면 불량 1개예요.\n" + InspectionControls.GradeKr,
                "Flip the motor and compare again. Mismatched colors count as one defect.\n" + InspectionControls.GradeEn);
            return;
        }

        motorButtons.SetActive(false);
        motorMatchManager.RemoveCurrentMotor();
        if (Practicing)
            PassSample();
        else
            CheckAnswer(answer);
    }

    private void PassSample()
    {
        PlaySfx(correctSfx, correctVolume);
        PlayerStatus.Instance.PassPracticeSample();
        if (!Practicing)
        {
            // Retrying the paid shift should start with a fresh clock and an empty ledger.
            if (SaveManager.Instance != null)
                SaveManager.Instance.SaveDailyCheckpoint();

            TimedPrompt("실제 근무 시작", "PAID SHIFT",
                "검수로 크레타를 벌고 연료를 써요. 연료 회복과 근무 연장을 강화할 수 있어요.\n키보드 [TAB]을 누르거나 우측 상단 ‘기술 강화 / 도구 보기’를 클릭하세요.",
                "Earn Creta and spend fuel. Upgrade fuel recovery or shift length.\nPress [TAB] on the keyboard or click Upgrade / Tools at the top right.");
        }
        GenerateQuestion();
    }

    private void PracticeHint(string korean, string english)
    {
        int number = PlayerStatus.Instance.PracticeSamplesCompleted + 1;
        ShowPrompt(IsEnglish() ? $"FIELD TRAINING   {number} / 3" : $"현장 교육   {number} / 3",
            IsEnglish() ? english : korean);
    }

    private void TimedPrompt(string headingKr, string headingEn, string kr, string en)
    {
        if (promptTimeout != null)
            StopCoroutine(promptTimeout);
        ShowPrompt(IsEnglish() ? headingEn : headingKr, IsEnglish() ? en : kr);
        promptTimeout = StartCoroutine(HidePromptAfterDelay());
    }

    private void ShowPrompt(string heading, string message)
    {
        if (firstShiftPrompt == null)
            return;
        firstShiftPrompt.text = $"<size=80%><color=#FF9559>{heading}</color></size>\\n{message}";
        SetPromptVisible(true);
    }

    private IEnumerator HidePromptAfterDelay()
    {
        yield return new WaitForSeconds(7f);
        SetPromptVisible(false);
        promptTimeout = null;
    }

    private void SetPromptVisible(bool visible)
    {
        if (firstShiftPrompt != null)
            firstShiftPrompt.transform.parent.gameObject.SetActive(visible);
    }

    private void CheckAnswer(
        InspectionResult playerAnswer
    )
    {
        if (PlayerStatus.Instance == null)
        {
            Debug.LogError(
                "PlayerStatus.Instance가 없습니다."
            );

            return;
        }


        bool correct;


        // =====================================================
        // 정답 판정
        // =====================================================

        if (openedWrongBox)
        {
            correct =
                false;


            Debug.Log(
                "미개봉 박스를 개봉함 → " +
                "모터 선택과 관계없이 오답"
            );
        }
        else
        {
            correct =
                playerAnswer ==
                currentAnswer;
        }


        Debug.Log(
            $"선택 : {playerAnswer}"
        );

        Debug.Log(
            $"정답 : {currentAnswer}"
        );


        // =====================================================
        // 정답
        // =====================================================

        if (correct)
        {
            PlaySfx(
                correctSfx,
                correctVolume
            );


            // =================================================
            // 정답 통계
            // =================================================

            correctCount++;

            PlayerStatus.Instance
                .successNumber++;


            // =================================================
            // 콤보 증가
            // =================================================

            comboCount++;


            PlayerStatus.Instance.comboNumber =
                comboCount;


            // =================================================
            // 수익
            // =================================================

            int reward =
                GetReward(
                    currentAnswer
                );


            PlayerStatus.Instance
                .AddEarnings(
                    reward
                );


            Debug.Log(
                $"정답! +{reward}"
            );


            Debug.Log(
                $"현재 콤보 : {comboCount}"
            );


            // =================================================
            // 콤보 신뢰도 보너스
            // =================================================

            if (
                comboCount >=
                trustComboThreshold
            )
            {
                PlayerStatus.Instance
                    .AddTrustChanges(
                        comboTrustReward
                    );


                Debug.Log(
                    $"★★★ {comboCount} COMBO! " +
                    $"신뢰도 +{comboTrustReward} ★★★"
                );
            }
        }


        // =====================================================
        // 오답
        // =====================================================

        else
        {
            PlaySfx(
                wrongSfx,
                wrongVolume
            );


            // =================================================
            // 오답 통계
            // =================================================

            wrongCount++;

            PlayerStatus.Instance.RecordInspectionMistake(currentCriteria);


            // =================================================
            // 콤보 초기화
            // =================================================

            comboCount =
                0;


            PlayerStatus.Instance.comboNumber =
                0;


            // =================================================
            // 신뢰도 패널티
            // =================================================

            trustPenalty = PlayerStatus.Instance.InspectionMistakePenalty;


            PlayerStatus.Instance
                .AddTrustChanges(
                    trustPenalty
                );


            Debug.Log(
                $"오답! 신뢰도 {trustPenalty}"
            );


            Debug.Log(
                "콤보가 0으로 초기화되었습니다."
            );


            // =================================================
            // 오답 사유 표시
            // =================================================

            string reason =
                currentWrongReason;


            if (string.IsNullOrEmpty(reason))
            {
                reason =
                    IsEnglish()
                        ? "The inspection does not match the criteria."
                        : "검수 기준과 일치하지 않습니다.";
            }


            ShowWrongReason(
                reason
            );


            // =================================================
            // 폐기 제품을 폐기하지 않은 경우
            // =================================================

            if (
                currentAnswer ==
                    InspectionResult.Discard &&
                playerAnswer !=
                    InspectionResult.Discard
            )
            {
                // 폭발 연출은 매번 실행
                if (failEffect != null)
                {
                    failEffect.Play();
                }


                // 안내 이미지는 전체 플레이 중 최초 1회만
                if (discardWarningNotice != null)
                {
                    discardWarningNotice.ShowNext();
                }
            }
        }


        // =====================================================
        // 연료 소비
        // =====================================================

        if (PlayerStatus.Instance.humanBody)
        {
            fuelCost =
                1;
        }
        else
        {
            fuelCost =
                2;
        }


        PlayerStatus.Instance
            .ReduceFuel(
                fuelCost
            );


        Debug.Log(
            $"연료 -{fuelCost}"
        );


        // =====================================================
        // 통계
        // =====================================================

        Debug.Log(
            $"[검사 통계] " +
            $"정답: {correctCount} / " +
            $"오답: {wrongCount} / " +
            $"현재 콤보: {comboCount}"
        );


        // =====================================================
        // Game Over
        // =====================================================

        if (
            PlayerStatus.Instance.trust <= 0
        )
        {
            Debug.Log(
                "GAME OVER - 신뢰도 부족"
            );

            return;
        }


        if (
            PlayerStatus.Instance.fuel <= 0
        )
        {
            Debug.Log(
                "GAME OVER - 연료 부족"
            );

            return;
        }


        // =====================================================
        // 다음 문제
        // =====================================================

        var player = PlayerStatus.Instance;
        int paidCount = player.successNumber + player.mistakeNumber;
        if (player.IsExhibition && paidCount == 1 && promptTimeout != null)
        {
            StopCoroutine(promptTimeout);
            promptTimeout = null;
            SetPromptVisible(false);
        }

        if ((guidedShift || player.IsExhibition) && paidCount == 3)
        {
            TimedPrompt("첫 퇴근", "END OF SHIFT",
                "계속 일해도 돼요. 오늘 번 크레타와 남은 연료를 정산하려면\n키보드 [P]를 누르거나 우측 상단 ‘업무 종료하기’를 클릭하세요.",
                "Keep working, or check your pay and remaining fuel.\nPress [P] on the keyboard or click End Work at the top right.");
        }

        GenerateQuestion();
    }


    // =========================================================
    // Reward
    // =========================================================

    private int GetReward(
        InspectionResult result
    )
    {
        switch (result)
        {
            case InspectionResult.Unopened:
                return unopenedReward;


            case InspectionResult.A:
                return aReward;


            case InspectionResult.B:
                return bReward;


            case InspectionResult.C:
                return cReward;


            case InspectionResult.Discard:
                return discardReward;
        }


        return 0;
    }
}
