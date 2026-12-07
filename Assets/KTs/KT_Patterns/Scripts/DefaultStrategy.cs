using System;
using UnityEngine;

namespace KTs.KT_Patterns.Scripts
{
    [Serializable]
    public class DefaultStrategy : IUnitStrategy
    {
        private const float UnitRadius = 0.5f;
        private const float AvoidanceLookAhead = 1.5f;
        private const float AvoidanceAngleStep = 5f;
        private const float AvoidanceMaxAngle = 90f;

        public GameContext Context { get; set; }

        public void Tick(UnitModel unit)
        {
            var closestDistance = float.MaxValue;
            var closestDiff = Vector3.zero;
            UnitModel closestUnit = null;
            foreach (var u in Context.Units)
            {
                if (!u.IsAlive || u.Team == unit.Team) continue;
                var diff = u.Position - unit.Position;
                var distance = diff.magnitude;
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestDiff = diff;
                    closestUnit = u;
                }
            }

            if (closestUnit == null)
                return;

            if (closestDistance <= unit.Team.Stats.AttackRange)
            {
                unit.Attack(closestUnit);
                return;
            }

            var direction = closestDiff;
            direction.y = 0f;
            if (direction.sqrMagnitude <= Mathf.Epsilon)
                return;

            direction.Normalize();
            direction = AvoidObstacles(unit.Position, direction);
            unit.Move(direction);
        }

        private Vector3 AvoidObstacles(Vector3 position, Vector3 direction)
        {
            var obstacles = Context.Grid?.obstacles;
            if (obstacles == null || obstacles.Length == 0)
                return direction;

            var flatPosition = new Vector3(position.x, 0f, position.z);
            if (!IsPathBlocked(flatPosition, direction, obstacles))
                return direction;

            var preferredSign = GetPreferredTurnSign(flatPosition, direction, obstacles);

            // Turn just enough to the preferred side to clear the obstacle.
            for (var angle = AvoidanceAngleStep; angle <= AvoidanceMaxAngle; angle += AvoidanceAngleStep)
            {
                var candidate = Quaternion.Euler(0f, preferredSign * angle, 0f) * direction;
                if (!IsPathBlocked(flatPosition, candidate, obstacles))
                    return candidate;
            }

            // Preferred side is blocked, so try the other one.
            for (var angle = AvoidanceAngleStep; angle <= AvoidanceMaxAngle; angle += AvoidanceAngleStep)
            {
                var candidate = Quaternion.Euler(0f, -preferredSign * angle, 0f) * direction;
                if (!IsPathBlocked(flatPosition, candidate, obstacles))
                    return candidate;
            }

            return direction;
        }

        private static float GetPreferredTurnSign(Vector3 position, Vector3 direction, Vector4[] obstacles)
        {
            var right = Vector3.Cross(Vector3.up, direction);

            foreach (var obstacle in obstacles)
            {
                if (!IntersectsObstacle(position, direction, obstacle))
                    continue;

                var center = new Vector3((obstacle.x + obstacle.z) * 0.5f, 0f,
                    (obstacle.y + obstacle.w) * 0.5f);
                var side = Vector3.Dot(center - position, right);

                // Steer to the side opposite of the obstacle center; fall back to turning right.
                return side > 0f ? -1f : 1f;
            }

            return 1f;
        }

        private static bool IsPathBlocked(Vector3 position, Vector3 direction, Vector4[] obstacles)
        {
            foreach (var obstacle in obstacles)
            {
                if (IntersectsObstacle(position, direction, obstacle))
                    return true;
            }

            return false;
        }

        private static bool IntersectsObstacle(Vector3 position, Vector3 direction, Vector4 obstacle)
        {
            var minX = obstacle.x - UnitRadius;
            var minZ = obstacle.y - UnitRadius;
            var maxX = obstacle.z + UnitRadius;
            var maxZ = obstacle.w + UnitRadius;

            var tMin = 0f;
            var tMax = AvoidanceLookAhead;

            if (!UpdateSlab(position.x, direction.x, minX, maxX, ref tMin, ref tMax))
                return false;
            if (!UpdateSlab(position.z, direction.z, minZ, maxZ, ref tMin, ref tMax))
                return false;

            // tMin == 0 means the unit already touches the expanded rectangle,
            // so it is allowed to slide along the obstacle instead of turning.
            return tMin > 0.001f && tMin <= tMax;
        }

        private static bool UpdateSlab(float origin, float direction, float min, float max,
            ref float tMin, ref float tMax)
        {
            if (Mathf.Abs(direction) < 0.0001f)
                return origin >= min && origin <= max;

            var t1 = (min - origin) / direction;
            var t2 = (max - origin) / direction;
            if (t1 > t2)
            {
                var temp = t1;
                t1 = t2;
                t2 = temp;
            }

            tMin = Mathf.Max(tMin, t1);
            tMax = Mathf.Min(tMax, t2);

            return tMin <= tMax;
        }
    }
}
