using System;
using UnityEngine;

namespace KTs.KT_Patterns.Scripts
{
    [Serializable]
    public struct UnitStats
    {
        public int health;
        public int damage;
        public float _movementSpeed;
        public float _attackCooldown;
    }

    public class UnitModel
    {
        private readonly UnitView _view;
        private readonly IUnitStrategy _strategy;

        private UnitStats _stats;

        private float _attackCooldownTimer;

        public bool CanAttack => _attackCooldownTimer <= 0;
        public Vector2 Position => new(_view.transform.position.x, _view.transform.position.z);

        public UnitModel(UnitView view, IUnitStrategy strategy, UnitStats stats)
        {
            _view = view;
            _strategy = strategy;
            _stats = stats;
        }

        public void Tick()
        {
            _attackCooldownTimer = Mathf.Max(0, _attackCooldownTimer - Time.deltaTime);
            _strategy.Tick(this);
        }

        public void Move(Vector2 planeDirection)
        {
            planeDirection.Normalize();
            var velocity = _stats._movementSpeed * Time.deltaTime * new Vector3(planeDirection.x, 0, planeDirection.y);
            _view.Move(velocity);
        }
    }
}