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
    public struct DamageBoxConfig
    {
        public DamageBox Prefab;
        public float Duration;
        public Vector3 LocalPosition;
        public Collider[] Ignore;
        public bool IgnoreOwner;
    }

    public static class DamageBoxService
    {
        private static readonly Dictionary<DamageBox, ObjectPool<DamageBox>> _pool = new();

        public static DamageBox Hit(DamageBoxConfig config, Collider owner, Action<Collider> onHit = null, Action<Collider> onExit = null)
        {
            if (!_pool.TryGetValue(config.Prefab, out var pool))
            {
                pool = _pool[config.Prefab] = new ObjectPool<DamageBox>(() => Object.Instantiate(config.Prefab),
                    o => o.gameObject.SetActive(true),
                    o => o.gameObject.SetActive(false));
            }

            var hitbox = pool.Get();
            hitbox.transform.SetPositionAndRotation(owner.transform.position + owner.transform.forward * config.LocalPosition.z + owner.transform.right * config.LocalPosition.x, owner.transform.rotation);
            hitbox.Owner = owner;
            hitbox.Config = config;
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
    
    public class DamageBox : MonoBehaviour
    {
        [HideInInspector] public Collider Owner;
        [HideInInspector] public DamageBoxConfig Config;

        public IReadOnlyList<Collider> Hits => _hits;

        private readonly List<Collider> _hits = new();

        public Action<Collider> onHit;
        public Action<Collider> onExit;

        private void OnTriggerEnter(Collider other)
        {
            if (Check(other))
            {
                _hits.Add(other);
                onHit?.Invoke(other);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (Check(other))
            {
                _hits.Remove(other);
                onExit?.Invoke(other);
            }
        }

        private bool Check(Collider other)
        {
            return !Config.IgnoreOwner || other != Owner && !Config.Ignore.Contains(other);
        }
    }
}