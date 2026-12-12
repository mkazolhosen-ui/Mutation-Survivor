using System.Collections.Generic;
using MutationSurvivor.Content;
using MutationSurvivor.Gameplay.Player;
using MutationSurvivor.Inputs;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MutationSurvivor.Tests
{
    internal static class PlayerTestUtil
    {
        public static PlayerDefinition NewDefinition() => ScriptableObject.CreateInstance<PlayerDefinition>();

        public static void SetFloat(Object target, string property, float value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(property).floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetBool(Object target, string property, bool value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(property).boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static PlayerRuntimeState NewState(out PlayerDefinition def)
        {
            def = NewDefinition();
            return new PlayerRuntimeState(def);
        }
    }

    public class PlayerMovementModelTests
    {
        private const float Dt = 0.02f;

        [Test]
        public void AcceleratesToFullSpeedWithinAccelTime()
        {
            Vector2 v = Vector2.zero;
            for (int i = 0; i < 5; i++) v = PlayerMovementModel.Step(v, Vector2.right, 6f, 0.08f, 0.06f, Dt);
            Assert.AreEqual(6f, v.x, 1e-3f);
        }

        [Test]
        public void DoesNotReachFullSpeedInstantlyWhenAccelTimeIsPositive()
        {
            Vector2 v = PlayerMovementModel.Step(Vector2.zero, Vector2.right, 6f, 0.08f, 0.06f, Dt);
            Assert.Less(v.x, 6f);
            Assert.Greater(v.x, 0f);
        }

        [Test]
        public void ZeroAccelTimeIsInstant()
        {
            Vector2 v = PlayerMovementModel.Step(Vector2.zero, Vector2.up, 6f, 0f, 0.06f, Dt);
            Assert.AreEqual(6f, v.y, 1e-4f);
        }

        [Test]
        public void DeceleratesToRestWithinDecelTime()
        {
            Vector2 v = new Vector2(6f, 0f);
            for (int i = 0; i < 4; i++) v = PlayerMovementModel.Step(v, Vector2.zero, 6f, 0.08f, 0.06f, Dt);
            Assert.AreEqual(0f, v.magnitude, 1e-3f);
        }

        [Test]
        public void AnalogInputScalesTargetSpeed()
        {
            Vector2 v = Vector2.zero;
            for (int i = 0; i < 20; i++) v = PlayerMovementModel.Step(v, new Vector2(0.5f, 0f), 6f, 0.08f, 0.06f, Dt);
            Assert.AreEqual(3f, v.x, 1e-3f);
        }

        [Test]
        public void OversizedInputIsClampedSoDiagonalIsNotFaster()
        {
            Vector2 v = Vector2.zero;
            for (int i = 0; i < 20; i++) v = PlayerMovementModel.Step(v, new Vector2(1f, 1f), 6f, 0.08f, 0.06f, Dt);
            Assert.AreEqual(6f, v.magnitude, 1e-3f);
        }
    }

    public class DashControllerTests
    {
        private const float Dt = 0.02f;
        private PlayerDefinition _def;

        [TearDown]
        public void TearDown()
        {
            if (_def != null) Object.DestroyImmediate(_def);
        }

        private PlayerRuntimeState State() => PlayerTestUtil.NewState(out _def);

        [Test]
        public void StartsWhenReadyAndRaisesFlags()
        {
            var s = State();
            var dash = new DashController(s);
            Assert.IsTrue(dash.TryStart(Vector2.right, Vector2.right));
            Assert.IsTrue(s.IsDashing);
            Assert.IsTrue(s.IsInvulnerable);
        }

        [Test]
        public void CannotStartWhileDashing()
        {
            var s = State();
            var dash = new DashController(s);
            dash.TryStart(Vector2.right, Vector2.right);
            Assert.IsFalse(dash.TryStart(Vector2.up, Vector2.up));
        }

        [Test]
        public void TravelsExactlyDashDistance()
        {
            var s = State();
            var dash = new DashController(s);
            dash.TryStart(Vector2.right, Vector2.right);
            Vector2 pos = Vector2.zero;
            int guard = 0;
            while (s.IsDashing && guard++ < 100) pos += dash.Tick(Dt) * Dt;
            Assert.IsFalse(s.IsDashing);
            Assert.AreEqual(s.DashDistance, pos.x, 1e-3f);
            Assert.AreEqual(0f, pos.y, 1e-4f);
        }

        [Test]
        public void InvulnerabilityEndsWithDash()
        {
            var s = State();
            var dash = new DashController(s);
            dash.TryStart(Vector2.right, Vector2.right);
            int guard = 0;
            while (s.IsDashing && guard++ < 100) dash.Tick(Dt);
            Assert.IsFalse(s.IsInvulnerable);
        }

        [Test]
        public void NoInvulnerabilityWhenDisabled()
        {
            var s = State();
            s.DashInvulnerable = false;
            var dash = new DashController(s);
            dash.TryStart(Vector2.right, Vector2.right);
            Assert.IsFalse(s.IsInvulnerable);
        }

        [Test]
        public void CooldownStartsAfterDashEndsAndBlocksRestart()
        {
            var s = State();
            var dash = new DashController(s);
            dash.TryStart(Vector2.right, Vector2.right);
            int guard = 0;
            while (s.IsDashing && guard++ < 100) dash.Tick(Dt);
            Assert.AreEqual(s.DashCooldown, s.DashCooldownRemaining, 1e-4f);
            Assert.IsFalse(dash.TryStart(Vector2.right, Vector2.right));
        }

        [Test]
        public void CanDashAgainAfterCooldownElapses()
        {
            var s = State();
            var dash = new DashController(s);
            dash.TryStart(Vector2.right, Vector2.right);
            int guard = 0;
            while (s.IsDashing && guard++ < 100) dash.Tick(Dt);
            for (int i = 0; i < 80; i++) dash.Tick(Dt); // 1.6 s > 1.5 s cooldown
            Assert.IsTrue(dash.TryStart(Vector2.right, Vector2.right));
        }

        [Test]
        public void DirectionUsesNormalizedMoveInput()
        {
            var s = State();
            var dash = new DashController(s);
            dash.TryStart(new Vector2(0f, 0.5f), Vector2.right);
            Vector2 v = dash.Tick(Dt);
            Assert.AreEqual(0f, v.x, 1e-4f);
            Assert.AreEqual(s.DashDistance / s.DashDuration, v.y, 1e-3f);
        }

        [Test]
        public void DirectionFallsBackToFacingWhenNoInput()
        {
            var s = State();
            var dash = new DashController(s);
            dash.TryStart(Vector2.zero, Vector2.left);
            Assert.Less(dash.Tick(Dt).x, 0f);
        }

        [Test]
        public void DirectionFallsBackToRightWhenNoInputAndNoFacing()
        {
            var s = State();
            var dash = new DashController(s);
            dash.TryStart(Vector2.zero, Vector2.zero);
            Assert.Greater(dash.Tick(Dt).x, 0f);
        }
    }

    public class AimControllerTests
    {
        private PlayerDefinition _def;

        [TearDown]
        public void TearDown()
        {
            if (_def != null) Object.DestroyImmediate(_def);
        }

        private AimController NewAim(out PlayerRuntimeState s)
        {
            s = PlayerTestUtil.NewState(out _def);
            return new AimController(s);
        }

        [Test]
        public void FirstPointerSampleDoesNotEngageManualAim()
        {
            var aim = NewAim(out _);
            aim.Tick(0.016f, new Vector2(500f, 300f), Vector2.zero);
            Assert.IsFalse(aim.IsManual);
        }

        [Test]
        public void PointerMovementEngagesManualAim()
        {
            var aim = NewAim(out _);
            aim.Tick(0.016f, new Vector2(500f, 300f), Vector2.zero);
            aim.Tick(0.016f, new Vector2(560f, 300f), Vector2.zero);
            Assert.IsTrue(aim.IsManual);
            Assert.AreEqual(AimSource.Pointer, aim.Source);
        }

        [Test]
        public void JitterBelowThresholdDoesNotEngage()
        {
            var aim = NewAim(out _);
            aim.Tick(0.016f, new Vector2(500f, 300f), Vector2.zero);
            aim.Tick(0.016f, new Vector2(502f, 300f), Vector2.zero);
            Assert.IsFalse(aim.IsManual);
        }

        [Test]
        public void ReturnsToAutoAfterTimeoutWithoutMovement()
        {
            var aim = NewAim(out var s);
            aim.Tick(0.016f, new Vector2(500f, 300f), Vector2.zero);
            aim.Tick(0.016f, new Vector2(560f, 300f), Vector2.zero);
            aim.Tick(s.ManualAimTimeout * 0.5f, new Vector2(560f, 300f), Vector2.zero);
            Assert.IsTrue(aim.IsManual);
            aim.Tick(s.ManualAimTimeout * 0.6f, new Vector2(560f, 300f), Vector2.zero);
            Assert.IsFalse(aim.IsManual);
        }

        [Test]
        public void FrozenTimeDoesNotRunTheTimeout()
        {
            var aim = NewAim(out _);
            aim.Tick(0.016f, new Vector2(500f, 300f), Vector2.zero);
            aim.Tick(0.016f, new Vector2(560f, 300f), Vector2.zero);
            for (int i = 0; i < 1000; i++) aim.Tick(0f, new Vector2(560f, 300f), Vector2.zero);
            Assert.IsTrue(aim.IsManual);
        }

        [Test]
        public void HeldStickIsManualAndReleaseReturnsToAutoImmediately()
        {
            var aim = NewAim(out _);
            aim.Tick(0.016f, Vector2.zero, new Vector2(0.8f, 0f));
            Assert.IsTrue(aim.IsManual);
            Assert.AreEqual(AimSource.Stick, aim.Source);
            aim.Tick(0.016f, Vector2.zero, Vector2.zero);
            Assert.IsFalse(aim.IsManual);
        }

        [Test]
        public void StickInsideDeadzoneIsIgnored()
        {
            var aim = NewAim(out _);
            aim.Tick(0.016f, Vector2.zero, new Vector2(0.1f, 0f));
            Assert.IsFalse(aim.IsManual);
        }
    }

    public class PlayerDefinitionTests
    {
        [Test]
        public void DefaultsAreValidExceptId()
        {
            var def = PlayerTestUtil.NewDefinition();
            var errors = new List<string>();
            def.Validate(errors);
            Assert.AreEqual(1, errors.Count, string.Join("; ", errors));
            Assert.IsTrue(errors[0].Contains("Id is empty"));
            Object.DestroyImmediate(def);
        }

        [TestCase("moveSpeed", 0f)]
        [TestCase("accelTime", -1f)]
        [TestCase("decelTime", -1f)]
        [TestCase("dashDistance", 0f)]
        [TestCase("dashDuration", 0f)]
        [TestCase("dashCooldown", -0.1f)]
        [TestCase("manualAimTimeout", -1f)]
        [TestCase("pointerMoveThresholdPixels", -1f)]
        [TestCase("radius", 0f)]
        public void InvalidValuesAreReported(string field, float value)
        {
            var def = PlayerTestUtil.NewDefinition();
            PlayerTestUtil.SetFloat(def, field, value);
            var errors = new List<string>();
            def.Validate(errors);
            Assert.IsTrue(errors.Exists(e => e.Contains(field)), string.Join("; ", errors));
            Object.DestroyImmediate(def);
        }

        [Test]
        public void RuntimeStateCopiesDefinitionWithoutMutatingIt()
        {
            var def = PlayerTestUtil.NewDefinition();
            var state = new PlayerRuntimeState(def);
            float original = def.MoveSpeed;
            state.MoveSpeed *= 2f;
            Assert.AreEqual(original, def.MoveSpeed);
            Assert.AreEqual(original * 2f, state.MoveSpeed);
            Object.DestroyImmediate(def);
        }
    }

    public class TouchInputTests
    {
        private sealed class StubInput : IPlayerInput
        {
            public Vector2 Move { get; set; }
            public Vector2 AimDirection { get; set; }
            public Vector2 AimScreenPosition { get; set; }
            public bool DashPressedThisFrame { get; set; }
            public bool PausePressedThisFrame { get; set; }
        }

        [Test]
        public void MoveIsAnalogAndClampedToUnitLength()
        {
            var t = new TouchPlayerInput(() => 0);
            t.SetMove(new Vector2(0.3f, 0f));
            Assert.AreEqual(0.3f, t.Move.magnitude, 1e-4f);
            t.SetMove(new Vector2(3f, 4f));
            Assert.AreEqual(1f, t.Move.magnitude, 1e-4f);
        }

        [Test]
        public void DashIsTrueOnlyInThePressFrame()
        {
            int frame = 10;
            var t = new TouchPlayerInput(() => frame);
            Assert.IsFalse(t.DashPressedThisFrame);
            t.PressDash();
            Assert.IsTrue(t.DashPressedThisFrame);
            frame++;
            Assert.IsFalse(t.DashPressedThisFrame);
        }

        [Test]
        public void AimDirectionIsClamped()
        {
            var t = new TouchPlayerInput(() => 0);
            t.SetAimDirection(new Vector2(5f, 0f));
            Assert.AreEqual(1f, t.AimDirection.magnitude, 1e-4f);
        }

        [Test]
        public void CompositeTakesLargerMoveAndOrsButtons()
        {
            var a = new StubInput { Move = new Vector2(0.3f, 0f) };
            var b = new StubInput { Move = new Vector2(0f, 0.8f), DashPressedThisFrame = true };
            var c = new CompositePlayerInput(a, b);
            Assert.AreEqual(new Vector2(0f, 0.8f), c.Move);
            Assert.IsTrue(c.DashPressedThisFrame);
            Assert.IsFalse(c.PausePressedThisFrame);
        }

        [Test]
        public void CompositeUsesPrimaryPointerPosition()
        {
            var a = new StubInput { AimScreenPosition = new Vector2(10f, 20f) };
            var b = new StubInput { AimScreenPosition = new Vector2(99f, 99f) };
            Assert.AreEqual(new Vector2(10f, 20f), new CompositePlayerInput(a, b).AimScreenPosition);
        }
    }
}
