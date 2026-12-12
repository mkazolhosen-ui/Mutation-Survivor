using System.Collections;
using System.Reflection;
using MutationSurvivor.Content;
using MutationSurvivor.Gameplay.Player;
using MutationSurvivor.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MutationSurvivor.Tests
{
    public class PlayerVisualAdapterTests
    {
        private GameObject _root;
        private GameObject _visual;
        private PlayerDefinition _def;
        private PlayerRuntimeState _state;

        [SetUp]
        public void SetUp()
        {
            _def = ScriptableObject.CreateInstance<PlayerDefinition>();
            _state = new PlayerRuntimeState(_def);
            _root = new GameObject("Root");
            _visual = new GameObject("Visual");
            _visual.transform.SetParent(_root.transform, false);
            var adapter = _root.AddComponent<PlayerVisualAdapter>();
            typeof(PlayerVisualAdapter).GetField("visual", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(adapter, _visual.transform);
            adapter.Initialize(_state);
        }

        [TearDown]
        public void TearDown()
        {
            if (_root != null) Object.Destroy(_root);
            if (_def != null) Object.Destroy(_def);
        }

        [UnityTest]
        public IEnumerator VisualFacesPlanarUpAsWorldPlusZ()
        {
            _state.Facing = Vector2.up;
            yield return null;
            Assert.AreEqual(0f, Vector3.Distance(Vector3.forward, _visual.transform.forward), 1e-4f);
        }

        [UnityTest]
        public IEnumerator VisualFacesPlanarRightAsWorldPlusX()
        {
            _state.Facing = Vector2.right;
            yield return null;
            Assert.AreEqual(0f, Vector3.Distance(Vector3.right, _visual.transform.forward), 1e-4f);
        }

        [UnityTest]
        public IEnumerator VisualRotationNeverChangesTheRootOrItsHeight()
        {
            _state.Facing = new Vector2(-1f, -1f);
            yield return null;
            Assert.AreEqual(Quaternion.identity, _root.transform.rotation);
            Assert.AreEqual(Vector3.zero, _root.transform.position);
        }
    }
}
