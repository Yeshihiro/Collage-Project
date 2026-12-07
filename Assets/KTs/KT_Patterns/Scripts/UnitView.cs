using TMPro;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace KTs.KT_Patterns.Scripts
{
    public class UnitView : MonoBehaviour
    {
        private static ObjectPool<UnitView> _pool;

        [SerializeField] private Renderer _renderer;
        [SerializeField] private ParticleSystem _particleSystem;
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private Transform _menuTransform;
        [SerializeField] private Slider _healthSlider;
        [SerializeField] private TMP_Text _teamText;
        [SerializeField] private float _rotationSpeed = 10f;

        private Camera _camera;

        private float _movementHalfSize = float.PositiveInfinity;

        private void Awake()
        {
            _camera = Camera.main;
            _renderer.material = new Material(_renderer.material);
        }

        private void OnDestroy()
        {
            Destroy(_renderer.material);
        }

        private void LateUpdate()
        {
            if (_menuTransform == null || _camera == null)
                return;

            var direction = _menuTransform.position - _camera.transform.position;
            direction.x = 0;
            direction.Normalize();
            _menuTransform.forward = direction;
        }

        private void FixedUpdate()
        {
            var position = _rigidbody.position;
            var clampedPosition = ClampToArea(position);
            _rigidbody.MovePosition(clampedPosition);
        }

        public void Init(Team team, float movementHalfSize)
        {
            _renderer.material.color = team.Color;
            _teamText.text = team.Name;
            SetMovementBounds(movementHalfSize);
        }

        public void Appearance()
        {
            _particleSystem.Play();
        }

        public void SetHealth(int current, int max)
        {
            _healthSlider.maxValue = Mathf.Max(1, max);
            _healthSlider.value = Mathf.Clamp(current, 0, _healthSlider.maxValue);
        }

        public void SetMovementBounds(float halfSize)
        {
            _movementHalfSize = Mathf.Max(0f, halfSize);
        }

        public void Move(Vector3 velocity)
        {
            _rigidbody.MovePosition(ClampToArea(_rigidbody.position + velocity));

            if (velocity.sqrMagnitude <= Mathf.Epsilon)
                return;

            var targetRotation = Quaternion.LookRotation(velocity);
            var rotationStep = 1f - Mathf.Exp(-_rotationSpeed * Time.deltaTime);
            _rigidbody.MoveRotation(Quaternion.Slerp(_rigidbody.rotation, targetRotation, rotationStep));
        }

        private Vector3 ClampToArea(Vector3 position)
        {
            position.x = Mathf.Clamp(position.x, -_movementHalfSize, _movementHalfSize);
            position.z = Mathf.Clamp(position.z, -_movementHalfSize, _movementHalfSize);
            return position;
        }

        public UnitView Clone() => Clone(this);
        public void Release() => _pool.Release(this);

        private static UnitView Clone(UnitView prototype)
        {
            if (_pool == null)
            {
                _pool = new ObjectPool<UnitView>(() => Instantiate(prototype, GameObject.Find("---WORLD---").transform),
                    v => { v.gameObject.SetActive(true); },
                    v => { v.gameObject.SetActive(false); });
            }

            return _pool.Get();
        }
    }
}