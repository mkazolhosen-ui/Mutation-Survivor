using System.Collections;
using MutationSurvivor.Content;
using MutationSurvivor.Gameplay.Player;
using MutationSurvivor.Inputs;
using MutationSurvivor.Physics3D;
using MutationSurvivor.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MutationSurvivor.Tests
{
    /// <summary>
    /// PlayMode tests of the 3D player adapter (replaces PlayerControllerTests, which tested the Rigidbody2D controller).
    /// Objects are created by hand on the Default layer, which collides with itself in the Physics (3D) matrix.
    /// Planar convention: input (x, y) moves the body along world (X, Z).
    /// </summary>
    public class PlayerBody3DTests
    {
        private sealed class FakeInput : IPlayerInput
        {
            private bool _dash;
            public Vector2 Move { get; set; }
            public Vector2 AimScreenPosition { get; set; }
            public Vector2 AimDirection { get; set; }
            public bool PausePressedThisFrame => false;
            public void PressDash() => _dash = true;
            public void ClearDash() => _dash = false;
            public bool DashPressedThisFrame
            {
                get { bool d = _dash; _dash = false; return d; }
            }
        }

        private GameObject _go;
        private GameObject _wall;
        private GameObject _cameraGo;
        private RenderTexture _texture;
        private PlayerDefinition _def;
        private PlayerBody3D _controller;
        private FakeInput _input;

        [SetUp]
        public void SetUp()
        {
            Time.timeScale = 1f;
            _def = ScriptableObject.CreateInstance<PlayerDefinition>();
            _go = new GameObject("TestPlayer");
            _go.transform.position = Vector3.zero;
            var sphere = _go.AddComponent<SphereCollider>();
            sphere.radius = 0.5f;
            sphere.center = new Vector3(0f, 0.5f, 0f);
            _controller = _go.AddComponent<PlayerBody3D>(); // RequireComponent adds the Rigidbody; Awake applies the planar settings
            _input = new FakeInput();
            _controller.Initialize(_input, new PlayerRuntimeState(_def), null);
            _controller.AllowManualAim = true; // the optional override is what these tests cover; the default is tested separately
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            if (_go != null) Object.Destroy(_go);
            if (_wall != null) Object.Destroy(_wall);
            if (_cameraGo != null) Object.Destroy(_cameraGo);
            if (_texture != null) { _texture.Release(); Object.Destroy(_texture); }
            if (_def != null) Object.Destroy(_def);
        }

        private void MakeWall(Vector3 center, Vector3 size)
        {
            _wall = GameObject.CreatePrimitive(PrimitiveType.Cube); // BoxCollider (3D)
            _wall.transform.position = center;
            _wall.transform.localScale = size;
        }

        private Camera MakeOverheadCamera()
        {
            _cameraGo = new GameObject("TestCamera");
            var cam = _cameraGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            _texture = new RenderTexture(200, 100, 16); // fixed pixel size, independent of any Game view
            cam.targetTexture = _texture;
            FixedTopDownCamera.ApplyPose(_cameraGo.transform);
            return cam;
        }

        [UnityTest]
        public IEnumerator PlanarInputXMovesAlongWorldX()
        {
            _input.Move = Vector2.right;
            yield return new WaitForFixedUpdate();
            Assert.Less(_controller.State.Speed, _controller.State.MoveSpeed, "should still be accelerating after one step");
            for (int i = 0; i < 25; i++) yield return new WaitForFixedUpdate();
            Assert.Greater(_go.transform.position.x, 0.5f);
            Assert.AreEqual(0f, _go.transform.position.z, 1e-3f);
            Assert.AreEqual(0f, _go.transform.position.y, 1e-3f);
            Assert.AreEqual(_controller.State.MoveSpeed, _controller.State.Speed, 1e-2f);
        }

        [UnityTest]
        public IEnumerator PlanarInputYMovesAlongWorldZ()
        {
            _input.Move = Vector2.up; // screen up = +Z
            for (int i = 0; i < 26; i++) yield return new WaitForFixedUpdate();
            Assert.Greater(_go.transform.position.z, 0.5f);
            Assert.AreEqual(0f, _go.transform.position.x, 1e-3f);
            Assert.AreEqual(0f, _go.transform.position.y, 1e-3f);
        }

        [UnityTest]
        public IEnumerator StopsAfterInputIsReleased()
        {
            _input.Move = Vector2.right;
            for (int i = 0; i < 10; i++) yield return new WaitForFixedUpdate();
            _input.Move = Vector2.zero;
            for (int i = 0; i < 10; i++) yield return new WaitForFixedUpdate();
            Assert.AreEqual(0f, _controller.State.Speed, 1e-3f);
        }

        [UnityTest]
        public IEnumerator DashTravelsAboutDashDistance()
        {
            yield return new WaitForFixedUpdate();
            _input.PressDash();
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(_controller.State.DashDistance, _go.transform.position.x, 0.2f);
            Assert.IsFalse(_controller.State.IsDashing);
        }

        [UnityTest]
        public IEnumerator DashIsStoppedByAWall()
        {
            MakeWall(new Vector3(2.5f, 1f, 0f), new Vector3(1f, 2f, 10f)); // left face at x = 2.0
            yield return new WaitForFixedUpdate();
            _input.PressDash();
            yield return new WaitForSeconds(0.5f);
            Assert.Less(_go.transform.position.x, 1.6f, "sphere radius 0.5 + wall face at 2.0");
        }

        [UnityTest]
        public IEnumerator DashDoesNotTunnelThroughAThinWall()
        {
            // Dash speed is 20 u/s = 0.4 m per 0.02 s step; this wall is only 0.1 m thick (left face at x = 1.45).
            MakeWall(new Vector3(1.5f, 1f, 0f), new Vector3(0.1f, 2f, 10f));
            yield return new WaitForFixedUpdate();
            _input.PressDash();
            yield return new WaitForSeconds(0.5f);
            Assert.Less(_go.transform.position.x, 1.2f, "the player must not end up on or past the thin wall");
        }

        [UnityTest]
        public IEnumerator StaysOnTheGroundPlaneAfterWallContactAndDash()
        {
            MakeWall(new Vector3(2.5f, 1f, 0f), new Vector3(1f, 2f, 10f));
            _input.Move = new Vector2(1f, 0.4f); // push diagonally into the wall
            yield return new WaitForFixedUpdate();
            _input.PressDash();
            yield return new WaitForSeconds(0.6f);
            for (int i = 0; i < 30; i++) yield return new WaitForFixedUpdate();
            Assert.AreEqual(0f, _go.transform.position.y, 1e-3f, "Y drift");
            Assert.Less(Quaternion.Angle(Quaternion.identity, _go.transform.rotation), 0.1f, "rotation must stay frozen");
            Assert.AreEqual(0f, _go.GetComponent<Rigidbody>().linearVelocity.y, 1e-3f);
        }

        [UnityTest]
        public IEnumerator SecondDashDuringCooldownIsIgnored()
        {
            yield return new WaitForFixedUpdate();
            _input.PressDash();
            yield return new WaitForSeconds(0.5f);
            float after = _go.transform.position.x;
            _input.PressDash();
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(after, _go.transform.position.x, 0.05f);
        }

        [UnityTest]
        public IEnumerator DoesNotMoveOrLatchDashWhileTimeScaleIsZero()
        {
            _input.Move = Vector2.right;
            Time.timeScale = 0f;
            _input.PressDash();
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.AreEqual(0f, _go.transform.position.magnitude, 1e-3f);
            _input.Move = Vector2.zero;
            yield return new WaitForSecondsRealtime(0.1f);
            _input.ClearDash(); // a real input action does not keep a press from a frozen frame
            Time.timeScale = 1f;
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(0f, _go.transform.position.magnitude, 0.05f);
        }

        [UnityTest]
        public IEnumerator PointerMovementEngagesManualAim()
        {
            _input.AimScreenPosition = new Vector2(100f, 100f);
            yield return null;
            _input.AimScreenPosition = new Vector2(300f, 100f);
            yield return null;
            Assert.IsTrue(_controller.State.IsManualAim);
        }

        [UnityTest]
        public IEnumerator ManualAimIsOffByDefaultAndFacingFollowsMovement()
        {
            _controller.AllowManualAim = false;
            _input.AimScreenPosition = new Vector2(100f, 100f);
            yield return null;
            _input.AimScreenPosition = new Vector2(400f, 100f);
            _input.AimDirection = Vector2.up;
            _input.Move = Vector2.right;
            yield return null;
            Assert.IsFalse(_controller.State.IsManualAim, "pointer and stick aim are ignored when manual aim is not allowed");
            Assert.AreEqual(1f, _controller.State.Facing.x, 1e-3f);
        }

        [UnityTest]
        public IEnumerator PointerConvertsThroughTheGroundPlane()
        {
            var cam = MakeOverheadCamera(); // 200x100 px, orthographic size 5: 0.1 world unit per pixel on both axes
            _controller.Initialize(_input, new PlayerRuntimeState(_def), cam);

            _input.AimScreenPosition = new Vector2(100f, 50f); // screen centre: first sample is only recorded
            yield return null;
            _input.AimScreenPosition = new Vector2(150f, 50f); // 50 px right of centre = +5 on X
            yield return null;
            Assert.IsTrue(_controller.State.IsManualAim);
            Assert.AreEqual(5f, _controller.State.ManualAimWorldPoint.x, 1e-2f, "screen right must be +X");
            Assert.AreEqual(0f, _controller.State.ManualAimWorldPoint.y, 1e-2f);
            Assert.AreEqual(1f, _controller.State.ManualAimDirection.x, 1e-3f);

            _input.AimScreenPosition = new Vector2(150f, 75f); // 25 px up of centre = +2.5 on Z
            yield return null;
            Assert.AreEqual(5f, _controller.State.ManualAimWorldPoint.x, 1e-2f);
            Assert.AreEqual(2.5f, _controller.State.ManualAimWorldPoint.y, 1e-2f, "screen up must be +Z (planar y)");
        }

        [UnityTest]
        public IEnumerator StickAimEngagesManualAimAndFacesStickDirection()
        {
            _input.AimDirection = Vector2.up;
            yield return null;
            Assert.IsTrue(_controller.State.IsManualAim);
            Assert.AreEqual(1f, _controller.State.Facing.y, 1e-3f);
            _input.AimDirection = Vector2.zero;
            yield return null;
            Assert.IsFalse(_controller.State.IsManualAim);
        }

        [Test]
        public void PlanarBodySettingsMatchTheApprovedSetup()
        {
            var rb = _go.GetComponent<Rigidbody>();
            Assert.IsFalse(rb.useGravity);
            Assert.IsFalse(rb.isKinematic);
            Assert.IsTrue((rb.constraints & RigidbodyConstraints.FreezePositionY) != 0);
            Assert.AreEqual(RigidbodyConstraints.FreezeRotation, rb.constraints & RigidbodyConstraints.FreezeRotation);
            Assert.AreEqual(CollisionDetectionMode.ContinuousDynamic, rb.collisionDetectionMode);
        }
    }
}
