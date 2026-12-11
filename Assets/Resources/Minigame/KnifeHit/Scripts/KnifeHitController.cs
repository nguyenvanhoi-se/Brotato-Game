using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MiniGames.KnifeHit
{
    public sealed class KnifeHitController : MonoBehaviour
    {
        public enum GameState
        {
            Ready,
            Playing,
            Victory,
            Defeat
        }

        [Header("Module")]
        [SerializeField] private KnifeHitConfig config;
        [SerializeField] private KnifeHitTarget target;
        [SerializeField] private Transform throwOrigin;
        [SerializeField] private Transform projectileRoot;
        [SerializeField] private Transform knifePreview;
        [SerializeField] private KnifeHitInput input;
        [SerializeField] private KnifeHitProjectile projectilePrefab;

        [Header("UI")]
        [SerializeField] private Text knifeCounter;
        [SerializeField] private Text successfulThrowCounter;
        [SerializeField] private Text instructionText;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private Text victoryText;
        [SerializeField] private GameObject defeatPanel;
        [SerializeField] private Text defeatText;
        [SerializeField] private Button retryButton;

        public GameState State { get; private set; } = GameState.Ready;
        public KnifeHitConfig Config => config;
        public KnifeHitTarget Target => target;
        public Transform ThrowOrigin => throwOrigin;
        public Transform ProjectileRoot => projectileRoot;
        public Transform KnifePreview => knifePreview;
        public KnifeHitInput Input => input;
        public KnifeHitProjectile ProjectilePrefab => projectilePrefab;
        public Text KnifeCounter => knifeCounter;
        public Text SuccessfulThrowCounter => successfulThrowCounter;
        public Text InstructionText => instructionText;
        public GameObject ResultPanel => resultPanel;
        public GameObject VictoryPanel => victoryPanel;
        public Text VictoryText => victoryText;
        public GameObject DefeatPanel => defeatPanel;
        public Text DefeatText => defeatText;
        public Button RetryButton => retryButton;
        public bool IsFoundationReady => config != null && config.IsValid &&
                                         target != null && target.IsConfigured &&
                                         throwOrigin != null && projectileRoot != null &&
                                         knifeCounter != null && successfulThrowCounter != null &&
                                         instructionText != null &&
                                         resultPanel != null && victoryPanel != null && victoryText != null &&
                                         defeatPanel != null && defeatText != null && retryButton != null;
        public bool IsCoreGameplayReady => IsFoundationReady && knifePreview != null &&
                                           input != null && projectilePrefab != null;

        private KnifeHitProjectile activeProjectile;
        private float nextThrowTime;
        private int remainingKnives;
        private int successfulThrowCount;
        private bool inputSubscribed;
        private bool runResultPublished;
        private bool runHasStarted;
        private float runStartedAt;
        private int retryInputBlockedThroughFrame = -1;

        public int RemainingKnives => remainingKnives;
        public int SuccessfulThrowCount => successfulThrowCount;
        public event Action<Vector3> ThrowStarted;
        public event Action<KnifeHitThrowResult> ThrowResolved;
        public event Action<KnifeHitRunResult> RunCompleted;
        internal bool BossAttempt { get; set; }

        private void Awake()
        {
            State = GameState.Ready;
            if (!IsFoundationReady)
            {
                Debug.LogError("KnifeHitController: thiếu tham chiếu Inspector hoặc config không hợp lệ.", this);
                return;
            }

            ResetRunUiAndState();
        }

        private void OnEnable()
        {
            if (retryButton != null) retryButton.onClick.AddListener(OnRetryClicked);
            EnableInputForState();
        }

        private void OnDisable()
        {
            if (retryButton != null) retryButton.onClick.RemoveListener(OnRetryClicked);
            DisableInput();
            ClearActiveProjectile();
            if (knifePreview != null) knifePreview.gameObject.SetActive(true);
        }

        private void LateUpdate()
        {
            if (activeProjectile == null || !activeProjectile.IsFlying || target == null) return;

            if (target.TryFindFirstHit(activeProjectile, out KnifeHitCollision.SweepHit hit))
            {
                if (hit.Kind == KnifeHitCollision.HitKind.Target)
                    ResolveSuccessfulHit(activeProjectile, hit);
                else
                    ResolveFailure(activeProjectile, KnifeHitOutcome.KnifeCollision, hit.Point,
                        "Dao va chạm với dao đã cắm.");
                return;
            }

            if (target.IsBeyondUpperBoundary(activeProjectile))
                ResolveFailure(activeProjectile, KnifeHitOutcome.MissOrOutOfBounds, Vector2.zero,
                    "Dao đã bay qua mục tiêu.");
        }

        private void Update()
        {
            if ((State != GameState.Victory && State != GameState.Defeat) || retryButton == null ||
                Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
                return;

            RectTransform retryRect = retryButton.transform as RectTransform;
            if (retryRect != null && RectTransformUtility.RectangleContainsScreenPoint(retryRect,
                    Mouse.current.position.ReadValue(), null))
                OnRetryClicked();
        }

        private void HandleThrowRequested()
        {
            if (!IsCoreGameplayReady || (State != GameState.Ready && State != GameState.Playing) ||
                activeProjectile != null || remainingKnives <= 0 || Time.unscaledTime < nextThrowTime ||
                Time.frameCount <= retryInputBlockedThroughFrame)
                return;

            if (State == GameState.Ready)
            {
                State = GameState.Playing;
                runHasStarted = true;
                runStartedAt = Time.unscaledTime;
            }
            nextThrowTime = Time.unscaledTime + config.ThrowCooldown;
            knifePreview.gameObject.SetActive(false);

            Vector3 spawnPosition = throwOrigin.position;
            activeProjectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity, projectileRoot);
            activeProjectile.Initialize(config.ProjectileSpeed);
            ThrowStarted?.Invoke(spawnPosition);
        }

        private void ResolveSuccessfulHit(KnifeHitProjectile projectile, KnifeHitCollision.SweepHit hit)
        {
            if (projectile != activeProjectile || !projectile.IsFlying) return;
            int projectileId = projectile.GetInstanceID();
            if (!target.TryAttachProjectile(projectile, hit, out string failureReason))
            {
                Debug.LogError("[KnifeHit] Knife attachment failed: " + failureReason, this);
                ResolveFailure(projectile, KnifeHitOutcome.KnifeCollision, hit.Point,
                    "Không thể gắn dao vào mục tiêu.");
                return;
            }

            activeProjectile = null;
            remainingKnives = Mathf.Max(0, remainingKnives - 1);
            successfulThrowCount++;
            UpdateCounters();
            bool completed = remainingKnives == 0;
            State = completed ? GameState.Victory : GameState.Playing;
            if (knifePreview != null) knifePreview.gameObject.SetActive(!completed);
            ThrowResolved?.Invoke(new KnifeHitThrowResult(KnifeHitOutcome.SuccessfulHit,
                projectileId, hit.Point, remainingKnives));
            if (completed) CompleteRun(KnifeHitRunOutcome.Victory, "Bạn đã hoàn thành lượt chơi!");
            else instructionText.text = "Dao đã cắm! Tiếp tục ném.";
        }

        private void ResolveFailure(KnifeHitProjectile projectile, KnifeHitOutcome outcome,
            Vector2 contactPoint, string instruction)
        {
            if (projectile != activeProjectile) return;
            projectile.StopFlight();
            int projectileId = projectile.GetInstanceID();
            activeProjectile = null;
            State = GameState.Defeat;
            if (knifePreview != null) knifePreview.gameObject.SetActive(false);
            Destroy(projectile.gameObject);
            ThrowResolved?.Invoke(new KnifeHitThrowResult(outcome, projectileId,
                contactPoint, remainingKnives));
            CompleteRun(KnifeHitRunOutcome.Defeat, instruction);
        }

        private void CompleteRun(KnifeHitRunOutcome outcome, string message)
        {
            if (runResultPublished) return;
            runResultPublished = true;
            State = outcome == KnifeHitRunOutcome.Victory ? GameState.Victory : GameState.Defeat;
            if (target != null) target.enabled = false;
            if (knifePreview != null) knifePreview.gameObject.SetActive(false);
            instructionText.text = message;
            victoryText.text = $"VICTORY\nĐã cắm {successfulThrowCount}/{config.RequiredKnifeCount} dao";
            defeatText.text = $"DEFEAT\nĐã cắm {successfulThrowCount}/{config.RequiredKnifeCount} dao";
            victoryPanel.SetActive(outcome == KnifeHitRunOutcome.Victory);
            defeatPanel.SetActive(outcome == KnifeHitRunOutcome.Defeat);
            resultPanel.SetActive(true);
            retryButton.interactable = !BossAttempt;
            if (BossAttempt) retryButton.gameObject.SetActive(false);
            DisableInput();
            RunCompleted?.Invoke(new KnifeHitRunResult(outcome, successfulThrowCount,
                config.RequiredKnifeCount, remainingKnives, runHasStarted ? Time.unscaledTime - runStartedAt : 0f));
        }

        private void OnRetryClicked()
        {
            if (BossAttempt || (State != GameState.Victory && State != GameState.Defeat)) return;

            retryInputBlockedThroughFrame = Time.frameCount;
            ClearActiveProjectile();
            if (target != null)
            {
                target.enabled = false;
                target.ResetForNewRun();
                target.enabled = true;
            }
            ResetRunUiAndState();
            EnableInputForState();
        }

        private void ResetRunUiAndState()
        {
            State = GameState.Ready;
            remainingKnives = config.RequiredKnifeCount;
            successfulThrowCount = 0;
            nextThrowTime = Time.unscaledTime;
            runStartedAt = 0f;
            runHasStarted = false;
            runResultPublished = false;
            if (knifePreview != null) knifePreview.gameObject.SetActive(true);
            knifeCounter.text = $"Dao còn: {remainingKnives}";
            successfulThrowCounter.text = $"Đã cắm: 0/{config.RequiredKnifeCount}";
            instructionText.text = "Chuột trái hoặc Space để ném dao.";
            victoryPanel.SetActive(false);
            defeatPanel.SetActive(false);
            resultPanel.SetActive(false);
            retryButton.interactable = false;
        }

        private void UpdateCounters()
        {
            knifeCounter.text = $"Dao còn: {remainingKnives}";
            successfulThrowCounter.text = $"Đã cắm: {successfulThrowCount}/{config.RequiredKnifeCount}";
        }

        private void EnableInputForState()
        {
            if (input == null || State == GameState.Victory || State == GameState.Defeat) return;
            input.enabled = true;
            if (inputSubscribed) return;
            input.ThrowRequested += HandleThrowRequested;
            inputSubscribed = true;
        }

        private void DisableInput()
        {
            if (input == null) return;
            if (inputSubscribed)
            {
                input.ThrowRequested -= HandleThrowRequested;
                inputSubscribed = false;
            }
            input.enabled = false;
        }

        private void ClearActiveProjectile()
        {
            if (activeProjectile == null) return;
            activeProjectile.StopFlight();
            Destroy(activeProjectile.gameObject);
            activeProjectile = null;
        }
    }
}
