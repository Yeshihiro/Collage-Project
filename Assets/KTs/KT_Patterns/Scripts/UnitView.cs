using TMPro;
using UnityEngine;
using UnityEngine.Pool;

namespace KTs.KT_Patterns.Scripts
{
    public class UnitView : MonoBehaviour
    {
        private static ObjectPool<UnitView> _pool;

        [SerializeField] private TMP_Text _teamText;
        [SerializeField] private Renderer _renderer;
        [SerializeField] private ParticleSystem _particleSystem;
        [SerializeField] private Rigidbody _rigidbody;

        private UnitController _controller;
        
        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
            _renderer.material = new Material(_renderer.material);
        }

        private void Update()
        {
            _teamText.transform.LookAt(-_camera.transform.position, _camera.transform.up);
        }

        private void OnDestroy()
        {
            Destroy(_renderer.material);
        }

        public void Init(UnitController controller, Team team)
        {
            _controller = controller;
            
            _teamText.text = team.name;
            _renderer.material.color = team.color;
        }

        public void Appearance()
        {
            _particleSystem.Play();
        }

        public void Move(Vector3 velocity)
        {
            _rigidbody.MovePosition(_rigidbody.position + velocity);
        }

        public UnitView Clone() => Clone(this);
        public void Release() => _pool.Release(this);
        
        private static UnitView Clone(UnitView prototype)
        {
            _pool ??= new ObjectPool<UnitView>(() => Instantiate(prototype),
                v => { v.gameObject.SetActive(true); },
                v => { v.gameObject.SetActive(false); });

            return _pool.Get();
        }
    }
}