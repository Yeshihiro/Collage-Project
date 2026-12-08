using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace KTs.Practice.Scripts
{
    [Serializable]
    public struct HitConfig
    {
        public Hitbox Prefab;
        public float Duration;
        public Collider[] Ignore;
    }

    public static class HitService
    {
        private static readonly Dictionary<Hitbox, ObjectPool<Hitbox>> _pool = new();

        public static Hitbox Hit(HitConfig config, Vector3 position, Quaternion rotation, Action<Collider> onHit = null,
            Action<Collider> onExit = null)
        {
            if (!_pool.TryGetValue(config.Prefab, out var pool))
            {
                pool = _pool[config.Prefab] = new ObjectPool<Hitbox>(() => Object.Instantiate(config.Prefab),
                    o => o.gameObject.SetActive(true),
                    o => o.gameObject.SetActive(false));
            }

            var hitbox = pool.Get();
            hitbox.transform.SetPositionAndRotation(position, rotation);
            hitbox.Ignore = config.Ignore;
            hitbox.onHit = onHit;
            hitbox.onExit = onExit;
            hitbox.StartCoroutine(HitboxLifetime());
            return hitbox;

            IEnumerator HitboxLifetime()
            {
                yield return new WaitForSeconds(config.Duration);
                pool.Release(hitbox);
            }
        }
    }
    
    public class Hitbox : MonoBehaviour
    {
        [HideInInspector] public Collider[] Ignore;

        public IReadOnlyList<Collider> Hits => _hits;

        private readonly List<Collider> _hits = new();

        public Action<Collider> onHit;
        public Action<Collider> onExit;

        private void OnTriggerEnter(Collider other)
        {
            if (!Ignore.Contains(other))
            {
                _hits.Add(other);
                onHit?.Invoke(other);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (!Ignore.Contains(other))
            {
                _hits.Remove(other);
                onExit?.Invoke(other);
            }
        }
    }
}