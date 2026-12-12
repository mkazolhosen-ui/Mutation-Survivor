using MutationSurvivor.Utilities;
using NUnit.Framework;
using UnityEngine;

namespace MutationSurvivor.Tests
{
    public class ComponentPoolTests
    {
        private GameObject _prefab;
        private GameObject _parent;

        [SetUp]
        public void SetUp()
        {
            _prefab = new GameObject("PrefabStandIn");
            _prefab.AddComponent<BoxCollider>();
            _prefab.SetActive(false);
            _parent = new GameObject("PoolParent");
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_prefab);
            Object.Destroy(_parent);
        }

        [Test]
        public void PrewarmCreatesInactiveInstances()
        {
            using var pool = new ComponentPool<BoxCollider>(_prefab.GetComponent<BoxCollider>(), _parent.transform, prewarm: 4);
            Assert.AreEqual(4, pool.CountInactive);
            Assert.AreEqual(0, pool.CountActive);
        }

        [Test]
        public void GetActivatesAndReleaseDeactivatesAndReuses()
        {
            using var pool = new ComponentPool<BoxCollider>(_prefab.GetComponent<BoxCollider>(), _parent.transform, prewarm: 1);
            var item = pool.Get();
            Assert.IsTrue(item.gameObject.activeSelf);
            pool.Release(item);
            Assert.IsFalse(item.gameObject.activeSelf);
            Assert.AreSame(item, pool.Get());
        }

        [Test]
        public void CallbacksRunOnGetAndRelease()
        {
            int got = 0, released = 0;
            using var pool = new ComponentPool<BoxCollider>(_prefab.GetComponent<BoxCollider>(), _parent.transform,
                onGet: _ => got++, onRelease: _ => released++);
            var item = pool.Get();
            pool.Release(item);
            Assert.AreEqual(1, got);
            Assert.AreEqual(1, released);
        }
    }
}
