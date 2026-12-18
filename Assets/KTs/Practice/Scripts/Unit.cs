using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KTs.Practice.Scripts
{
    [Serializable]
    public struct UnitConfig
    {
        public int Health;
        public int Defence;
        public int Damage;
    }

    public class Unit : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Collider _collider;
        [SerializeField] private HitConfig _hitConfig;
        [SerializeField] private UnitConfig _unitConfig;

        /// <summary>
        /// Called when unit gets damage,
        /// returns current health of unit.
        /// </summary>
        public event Action<int> damaged;

        /// <summary>
        /// Called when unit uses attack,
        /// returns damage of the attack.
        /// </summary>
        public event Action<int> attacked;
        public event Action died;

        protected void Awake()
        {
            _collider.sharedMaterial = new UnitPhysicsMaterial(this);
        }

        public void Attack() => Attack(_unitConfig.Damage, _hitConfig);
        public void Attack(int damage) => Attack(damage, _hitConfig);

        public virtual void Attack(int damage, HitConfig hitConfig)
        {
            HitService.Hit(hitConfig, _collider, onHit: c =>
                {
                    if (c.sharedMaterial is UnitPhysicsMaterial unitPhysicsMaterial)
                    {
                        var unit = unitPhysicsMaterial.Owner;
                        unit.TakeDamage(damage);
                    }
                });
            attacked?.Invoke(damage);
        }

        public virtual void TakeDamage(int damage)
        {
            (_unitConfig.Defence, damage) = (Mathf.Max(_unitConfig.Defence - damage, 0), Mathf.Max(damage - _unitConfig.Defence, 0));
            _unitConfig.Health -= damage;
            damaged?.Invoke(_unitConfig.Health);

            if (_unitConfig.Health <= 0)
                Die();
        }

        protected virtual void Die()
        {
            gameObject.SetActive(false);
            died?.Invoke();
        }
#if UNITY_EDITOR
        public void OnPointerClick(PointerEventData eventData)
        {
            Attack(_unitConfig.Damage);
        }
#endif
    }

    public class UnitPhysicsMaterial : PhysicsMaterial
    {
        public readonly Unit Owner;

        public UnitPhysicsMaterial(Unit owner)
        {
            Owner = owner;
        }
    }
}