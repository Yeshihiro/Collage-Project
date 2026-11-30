using System;
using System.Collections.Generic;
using UnityEngine;

namespace KTs.KT_Patterns.Scripts
{
    [Serializable]
    public class DefaultStrategy : IUnitStrategy
    {
        public GameContext Context { get; set; }
        private Dictionary<UnitModel, UnitModel> _closestEnemies = new();

        public void Tick(UnitModel unit)
        {
            var closestDistance = float.MaxValue;
            var closestDiff = Vector2.zero;
            foreach (var u in Context.units)
            {
                var diff = u.Position - unit.Position;
                var distance = diff.magnitude;
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestDiff = diff;
                }
            }
            unit.Move(closestDiff);
        }
    }
}