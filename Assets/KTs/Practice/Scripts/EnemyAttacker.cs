using System.Collections;
using UnityEngine;

namespace KTs.Practice.Scripts
{
    /// <summary>
    /// Makes an enemy periodically damage the player's <see cref="Soundness"/> while the player is in attack range.
    /// </summary>
    public class EnemyAttacker : MonoBehaviour
    {
        [Header("Attack")]
        [SerializeField] private float _attackInterval = 1f;
        [SerializeField] private float _attackDamage = 10f;
        [SerializeField] private float _attackRange = 3.5f;

        [Header("Feedback")]
        [SerializeField] private float _pulseAmount = 0.12f;
        [SerializeField] private float _pulseDuration = 0.15f;

        private Soundness _target;
        private Transform _targetTransform;
        private float _attackTimer;
        private Vector3 _baseScale;
        private Coroutine _pulseRoutine;

        public float AttackInterval => _attackInterval;
        public float AttackDamage => _attackDamage;
        public float AttackRange => _attackRange;
        public bool TargetInRange { get; private set; }

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        private void Update()
        {
            if (_target == null)
                _target = FindAnyObjectByType<Soundness>();

            if (_targetTransform == null)
            {
                WindRunnerMovement movement = FindAnyObjectByType<WindRunnerMovement>();
                if (movement != null)
                    _targetTransform = movement.transform;
                else
                    _targetTransform = FindAnyObjectByType<PlayerInteractor>()?.transform;
            }

            if (_target == null || _targetTransform == null)
            {
                TargetInRange = false;
                return;
            }

            if (_target.IsDefeated)
            {
                TargetInRange = false;
                _attackTimer = 0f;
                return;
            }

            TargetInRange = Vector3.Distance(transform.position, _targetTransform.position) <= _attackRange;
            if (!TargetInRange)
            {
                _attackTimer = 0f;
                return;
            }

            _attackTimer += Time.deltaTime;
            if (_attackTimer < _attackInterval)
                return;

            _attackTimer = 0f;
            Attack();
        }

        private void Attack()
        {
            if (_target == null || _target.IsDefeated)
                return;

            _target.TakeDamage(_attackDamage);
            PlayPulse();
        }

        private void PlayPulse()
        {
            if (_pulseAmount <= 0f || _pulseDuration <= 0f)
                return;

            if (_pulseRoutine != null)
                StopCoroutine(_pulseRoutine);

            _pulseRoutine = StartCoroutine(PulseRoutine());
        }

        private IEnumerator PulseRoutine()
        {
            Vector3 peak = _baseScale * (1f + _pulseAmount);
            float half = _pulseDuration * 0.5f;

            float t = 0f;
            while (t < half)
            {
                t += Time.deltaTime;
                transform.localScale = Vector3.Lerp(_baseScale, peak, t / half);
                yield return null;
            }

            t = 0f;
            while (t < half)
            {
                t += Time.deltaTime;
                transform.localScale = Vector3.Lerp(peak, _baseScale, t / half);
                yield return null;
            }

            transform.localScale = _baseScale;
            _pulseRoutine = null;
        }

        private void OnDisable()
        {
            if (_pulseRoutine != null)
            {
                StopCoroutine(_pulseRoutine);
                _pulseRoutine = null;
            }

            transform.localScale = _baseScale;
        }
    }
}
