using System;
using UnityEngine;

namespace KTs.KT_Patterns.Scripts
{
    [Serializable]
    public struct UnitStats
    {
        public int Health;
        public int Damage;
        public float MovementSpeed;
        public float AttackCooldown;
        public float AttackRange;
    }

    public class UnitModel
    {
        public Team Team { get; }

        public bool IsAlive => _health > 0;
        public bool CanAttack => IsAlive && _attackCooldownTimer <= 0;
        public int Health => _health;
        public int MaxHealth => _maxHealth;
        public Vector3 Position { get; private set; }

        public event Action<Vector3> MoveRequested;
        public event Action<int, int> HealthChanged;
        public event Action Died;

        private int _health;
        private readonly int _maxHealth;
        private float _attackCooldownTimer;

        public UnitModel(Team team, Vector3 position)
        {
            Team = team;
            Position = position;
            _health = Mathf.Max(1, team.Stats.Health);
            _maxHealth = _health;
        }

        public void SyncPosition(Vector3 position)
        {
            Position = position;
        }

        public void Tick()
        {
            if (!IsAlive)
                return;

            _attackCooldownTimer = Mathf.Max(0, _attackCooldownTimer - Time.deltaTime);
        }

        public void Move(Vector3 direction)
        {
            if (!IsAlive)
                return;

            direction.y = 0f;
            if (direction.sqrMagnitude <= Mathf.Epsilon)
                return;

            direction.Normalize();
            var velocity = Team.Stats.MovementSpeed * Time.deltaTime * direction;
            MoveRequested?.Invoke(velocity);
        }

        public void Attack(UnitModel target)
        {
            if (!CanAttack || target is not { IsAlive: true })
                return;

            _attackCooldownTimer = Team.Stats.AttackCooldown;
            target.TakeDamage(Team.Stats.Damage);
        }

        public void TakeDamage(int damage)
        {
            if (!IsAlive)
                return;

            _health -= damage;
            HealthChanged?.Invoke(_health, _maxHealth);

            if (!IsAlive)
                Died?.Invoke();
        }
    }
}
