using System.Collections;
using System.Collections.Generic;
using StrangeGame.Shop;
using TMPro;
using UnityEngine;
using Сurrency;

namespace KTs.Practice.Scripts
{
    /// <summary>
    /// Three-step onboarding flow:
    /// 1. Learn movement (WASD, sprint, jump) in place, without world waypoints.
    /// 2. Follow the navigation line to the enemies and defeat them.
    /// 3. Open the shop UI and purchase an item.
    /// </summary>
    public class TutorialBehaviour : MonoBehaviour
    {
        private const int TotalSteps = 3;

        [Header("References")]
        [SerializeField] private Transform _player;
        [SerializeField] private LineRenderer _navigationLine;
        [SerializeField] private TMP_Text _dialogueText;
        [SerializeField] private TMP_Text _progressText;
        [SerializeField] private GameObject _tutorialWindow;
        [SerializeField] private GameObject _hintText;
        [SerializeField] private WindRunnerMovement _movement;
        [SerializeField] private Soundness _soundness;
        [SerializeField] private ShopFacade _shopFacade;
        [SerializeField] private ShopWindow _shopWindow;

        [Header("Tutorial")]
        [SerializeField] private string _completeText = "Tutorial complete! Defeat enemies and spend gold in the shop.";
        [SerializeField] private float _timePerChar = 0.035f;
        [SerializeField] private float _completeHold = 3f;

        [Header("Step 1 - Basics")]
        [SerializeField] private float _moveDistance = 1.5f;
        [SerializeField] private float _sprintDistance = 1f;
        [SerializeField] private float _stepPause = 0.7f;

        [Header("Step 2 - Enemies")]
        [SerializeField] private float _lineHeightOffset = 1.2f;

        private Coroutine _typingCoroutine;
        private TMP_Text _hintLabel;
        private Transform _target;

        private void Start()
        {
            if (_tutorialWindow != null)
                _tutorialWindow.SetActive(false);

            if (_dialogueText != null)
            {
                _dialogueText.text = string.Empty;
                _dialogueText.maxVisibleCharacters = 0;
            }

            if (_hintText != null)
                _hintLabel = _hintText.GetComponent<TMP_Text>();

            SetTarget(null);
            SetHintVisible(false);

            StartCoroutine(StartRoutine());
        }

        private IEnumerator StartRoutine()
        {
            if (_tutorialWindow != null)
                _tutorialWindow.SetActive(true);

            if (_movement == null)
                _movement = _player != null ? _player.GetComponent<WindRunnerMovement>() : FindAnyObjectByType<WindRunnerMovement>();

            if (_soundness == null)
                _soundness = FindAnyObjectByType<Soundness>();

            SetProgress(1);
            yield return BasicsStepRoutine();
            if (IsDefeated())
                yield break;

            SetProgress(2);
            yield return EnemiesStepRoutine();
            if (IsDefeated())
                yield break;

            SetProgress(3);
            yield return ShopStepRoutine();
            if (IsDefeated())
                yield break;

            SetProgress(null);
            SetHint("TUTORIAL COMPLETE");

            if (!string.IsNullOrEmpty(_completeText))
            {
                StartTyping(_completeText);
                yield return WaitOrDefeat(_completeHold);
                FinishTyping();
            }

            SetHintVisible(false);

            if (_tutorialWindow != null)
                _tutorialWindow.SetActive(false);
        }

        // ------------------------------------------------------------------
        // Step 1: WASD, sprint and jump in place (no waypoint markers).
        // ------------------------------------------------------------------
        private IEnumerator BasicsStepRoutine()
        {
            Vector3 lastPosition = GetPlayerPosition();

            // Move with WASD.
            SetHint("MOVE:  W A S D");
            StartTyping("Use W, A, S, D to move around.");

            float moved = 0f;
            while (moved < _moveDistance)
            {
                if (IsDefeated())
                    yield break;

                Vector3 position = GetPlayerPosition();
                moved += HorizontalDistance(lastPosition, position);
                lastPosition = position;
                yield return null;
            }

            FinishTyping();
            yield return WaitOrDefeat(_stepPause);
            if (IsDefeated())
                yield break;

            // Sprint with Shift while moving.
            SetHint("SPRINT:  HOLD LEFT SHIFT");
            StartTyping("Hold Left Shift while moving to sprint.");

            float sprinted = 0f;
            while (sprinted < _sprintDistance)
            {
                if (IsDefeated())
                    yield break;

                Vector3 position = GetPlayerPosition();
                float delta = HorizontalDistance(lastPosition, position);
                lastPosition = position;

                if (delta > 0f && _movement != null && _movement.IsMoving && _movement.IsSprinting && _movement.IsGrounded)
                    sprinted += delta;

                yield return null;
            }

            FinishTyping();
            yield return WaitOrDefeat(_stepPause);
            if (IsDefeated())
                yield break;

            // Jump with Space.
            SetHint("JUMP:  SPACE");
            StartTyping("Press Space to jump.");

            while (_movement != null && _movement.VerticalVelocity <= 0.5f)
            {
                if (IsDefeated())
                    yield break;

                yield return null;
            }

            FinishTyping();
        }

        // ------------------------------------------------------------------
        // Step 2: point to the enemies with the navigation line and defeat them.
        // ------------------------------------------------------------------
        private IEnumerator EnemiesStepRoutine()
        {
            List<Unit> enemies = FindLiveEnemies();
            int total = enemies.Count;
            if (total == 0)
                yield break;

            int defeated = 0;

            void OnEnemyDied()
            {
                defeated++;
            }

            foreach (Unit enemy in enemies)
                enemy.died += OnEnemyDied;

            SetHint("ATTACK:  LEFT CLICK / ENTER");
            StartTyping($"Follow the golden line and defeat the enemies. Defeated 0 / {total}.");

            int lastShownDefeated = 0;
            try
            {
                while (defeated < total)
                {
                    if (IsDefeated())
                    {
                        SetTarget(null);
                        yield break;
                    }

                    if (defeated != lastShownDefeated)
                    {
                        lastShownDefeated = defeated;
                        StartTyping($"Keep going! Defeated {defeated} / {total}.");
                    }

                    SetTarget(FindNearestEnemy());
                    yield return null;
                }
            }
            finally
            {
                foreach (Unit enemy in enemies)
                {
                    if (enemy != null)
                        enemy.died -= OnEnemyDied;
                }
            }

            SetTarget(null);
            FinishTyping();
        }

        // ------------------------------------------------------------------
        // Step 3: open the shop UI and purchase an item.
        // ------------------------------------------------------------------
        private IEnumerator ShopStepRoutine()
        {
            if (_shopFacade == null)
                _shopFacade = FindAnyObjectByType<ShopFacade>(FindObjectsInactive.Include);
            if (_shopWindow == null && _shopFacade != null)
                _shopWindow = _shopFacade.GetComponent<ShopWindow>();

            bool purchased = false;

            void OnPurchaseCompleted(ShopItemDefinition item)
            {
                purchased = true;
            }

            if (_shopFacade != null)
                _shopFacade.PurchaseCompleted += OnPurchaseCompleted;

            int grantedGold = EnsureShopBudget();
            string closedPrompt = grantedGold > 0
                ? $"Here is {grantedGold} gold! Press B to open the Shop and buy an item."
                : "Press B to open the Shop, then purchase an item.";

            SetHint("SHOP:  B  ·  BUY:  CLICK");
            bool shopOpen = false;
            StartTyping(closedPrompt);

            try
            {
                while (!purchased)
                {
                    if (IsDefeated())
                        yield break;

                    bool isOpen = _shopWindow != null && _shopWindow.gameObject.activeInHierarchy;
                    if (isOpen != shopOpen)
                    {
                        shopOpen = isOpen;
                        StartTyping(shopOpen
                            ? "Great! Click BUY on an item to purchase it."
                            : closedPrompt);
                    }

                    yield return null;
                }
            }
            finally
            {
                if (_shopFacade != null)
                    _shopFacade.PurchaseCompleted -= OnPurchaseCompleted;
            }

            FinishTyping();
        }

        private int EnsureShopBudget()
        {
            if (_shopFacade == null || _shopFacade.Catalog == null)
                return 0;

            int cheapest = int.MaxValue;
            foreach (ShopItemDefinition item in _shopFacade.Catalog.Items)
            {
                if (item == null || !item.IsValid)
                    continue;

                if (!string.Equals(item.ResourceId, "gold", System.StringComparison.OrdinalIgnoreCase))
                    continue;

                cheapest = Mathf.Min(cheapest, item.Price);
            }

            if (cheapest == int.MaxValue || cheapest <= 0)
                return 0;

            WalletManager wallet = WalletManager.Instance;
            int gold = wallet.GetCurrency(TypeCurrency.Gold);
            if (gold >= cheapest)
                return 0;

            int grant = cheapest - gold;
            wallet.AddCurrency(TypeCurrency.Gold, grant);
            return grant;
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------
        private List<Unit> FindLiveEnemies()
        {
            List<Unit> result = new List<Unit>();
            EnemyAttacker[] attackers = FindObjectsByType<EnemyAttacker>(FindObjectsInactive.Exclude);

            foreach (EnemyAttacker attacker in attackers)
            {
                if (attacker == null)
                    continue;

                Unit unit = attacker.GetComponent<Unit>();
                if (unit != null)
                    result.Add(unit);
            }

            return result;
        }

        private Transform FindNearestEnemy()
        {
            EnemyAttacker[] attackers = FindObjectsByType<EnemyAttacker>(FindObjectsInactive.Exclude);
            Transform nearest = null;
            float nearestSqr = float.MaxValue;
            Vector3 origin = GetPlayerPosition();

            foreach (EnemyAttacker attacker in attackers)
            {
                if (attacker == null)
                    continue;

                float sqr = (attacker.transform.position - origin).sqrMagnitude;
                if (sqr < nearestSqr)
                {
                    nearestSqr = sqr;
                    nearest = attacker.transform;
                }
            }

            return nearest;
        }

        private bool IsDefeated()
        {
            if (_soundness == null)
                _soundness = FindAnyObjectByType<Soundness>();

            return _soundness != null && _soundness.IsDefeated;
        }

        private Vector3 GetPlayerPosition()
        {
            if (_player != null)
                return _player.position;

            if (_movement != null)
                return _movement.transform.position;

            return transform.position;
        }

        private static float HorizontalDistance(Vector3 from, Vector3 to)
        {
            from.y = 0f;
            to.y = 0f;
            return Vector3.Distance(from, to);
        }

        private IEnumerator WaitOrDefeat(float seconds)
        {
            float elapsed = 0f;
            while (elapsed < seconds)
            {
                if (IsDefeated())
                    yield break;

                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        private void SetTarget(Transform target)
        {
            _target = target;

            if (_navigationLine != null && target == null)
                _navigationLine.enabled = false;
        }

        private void SetHint(string text)
        {
            if (_hintText == null)
                return;

            if (_hintLabel == null)
                _hintLabel = _hintText.GetComponent<TMP_Text>();

            if (_hintLabel != null)
                _hintLabel.text = text;

            if (!_hintText.activeSelf)
                _hintText.SetActive(true);
        }

        private void SetHintVisible(bool visible)
        {
            if (_hintText != null && _hintText.activeSelf != visible)
                _hintText.SetActive(visible);
        }

        private void SetProgress(int? currentStep)
        {
            if (_progressText == null)
                return;

            if (currentStep.HasValue)
            {
                _progressText.text = $"{currentStep.Value} / {TotalSteps}";
                _progressText.gameObject.SetActive(true);
            }
            else
            {
                _progressText.text = string.Empty;
                _progressText.gameObject.SetActive(false);
            }
        }

        private void StartTyping(string text)
        {
            StopTyping();

            if (_dialogueText == null)
                return;

            _typingCoroutine = StartCoroutine(TypingRoutine(text ?? string.Empty));
        }

        private void FinishTyping()
        {
            StopTyping();

            if (_dialogueText != null)
                _dialogueText.maxVisibleCharacters = _dialogueText.text.Length;
        }

        private void StopTyping()
        {
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _typingCoroutine = null;
            }
        }

        private IEnumerator TypingRoutine(string text)
        {
            _dialogueText.text = text;
            _dialogueText.maxVisibleCharacters = 0;

            for (int i = 1; i <= text.Length; i++)
            {
                _dialogueText.maxVisibleCharacters = i;
                yield return new WaitForSeconds(_timePerChar);
            }

            _dialogueText.maxVisibleCharacters = text.Length;
            _typingCoroutine = null;
        }

        private void Update()
        {
            if (_navigationLine == null)
                return;

            bool windowOpen = _tutorialWindow == null || _tutorialWindow.activeInHierarchy;

            if (_player == null || _target == null || !windowOpen || IsDefeated())
            {
                if (_navigationLine.enabled)
                    _navigationLine.enabled = false;
                return;
            }

            _navigationLine.enabled = true;
            Vector3 offset = Vector3.up * _lineHeightOffset;
            _navigationLine.SetPosition(0, _player.position + offset);
            _navigationLine.SetPosition(1, _target.position + offset);
        }
    }
}
