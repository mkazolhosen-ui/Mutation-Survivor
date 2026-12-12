using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace MutationSurvivor.Utilities
{
    /// <summary>
    /// Small reusable prefab pool built on UnityEngine.Pool.ObjectPool (no custom pooling framework).
    /// Intended for projectiles, enemies, damage numbers, effects. Usage rule: create one pool per prefab,
    /// owned by the system that spawns it (not global); Get() activates, Release() deactivates.
    /// Objects returned to the pool must reset their own state in the onGet callback.
    /// Pooling thresholds (what to pool, sizes) are Pending until profiled on target devices.
    /// </summary>
    public sealed class ComponentPool<T> : IDisposable where T : Component
    {
        private readonly ObjectPool<T> _pool;

        public int CountInactive => _pool.CountInactive;
        public int CountActive => _pool.CountActive;

        public ComponentPool(T prefab, Transform parent, int prewarm = 0, int maxSize = 256,
            Action<T> onGet = null, Action<T> onRelease = null)
        {
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));

            _pool = new ObjectPool<T>(
                createFunc: () =>
                {
                    var instance = UnityEngine.Object.Instantiate(prefab, parent);
                    instance.gameObject.SetActive(false);
                    return instance;
                },
                actionOnGet: item =>
                {
                    item.gameObject.SetActive(true);
                    onGet?.Invoke(item);
                },
                actionOnRelease: item =>
                {
                    onRelease?.Invoke(item);
                    item.gameObject.SetActive(false);
                },
                actionOnDestroy: item =>
                {
                    if (item != null) UnityEngine.Object.Destroy(item.gameObject);
                },
                collectionCheck: false,
                defaultCapacity: Mathf.Max(prewarm, 8),
                maxSize: maxSize);

            if (prewarm > 0)
            {
                var temp = new List<T>(prewarm);
                for (int i = 0; i < prewarm; i++) temp.Add(_pool.Get());
                for (int i = 0; i < temp.Count; i++) _pool.Release(temp[i]);
            }
        }

        public T Get() => _pool.Get();

        public void Release(T item) => _pool.Release(item);

        public void Dispose() => _pool.Dispose();
    }
}
