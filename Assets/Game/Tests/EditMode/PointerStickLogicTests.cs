using MutationSurvivor.Inputs;
using NUnit.Framework;
using UnityEngine;

namespace MutationSurvivor.Tests
{
    public sealed class PointerStickLogicTests
    {
        private const float Radius = 100f;

        [Test]
        public void NotPressedGivesZero()
        {
            var s = new PointerStickLogic();
            s.Update(false, new Vector2(50f, 50f), Radius);
            Assert.AreEqual(Vector2.zero, s.Move);
            Assert.IsFalse(s.Active);
        }

        [Test]
        public void PressSetsOriginAndGivesZeroMove()
        {
            var s = new PointerStickLogic();
            s.Update(true, new Vector2(200f, 300f), Radius);
            Assert.IsTrue(s.Active);
            Assert.AreEqual(new Vector2(200f, 300f), s.Origin);
            Assert.AreEqual(Vector2.zero, s.Move);
        }

        [Test]
        public void DragGivesProportionalMove()
        {
            var s = new PointerStickLogic();
            s.Update(true, Vector2.zero, Radius);
            s.Update(true, new Vector2(50f, 0f), Radius);
            Assert.AreEqual(0.5f, s.Move.x, 1e-4f);
            Assert.AreEqual(0f, s.Move.y, 1e-4f);
        }

        [Test]
        public void DragInsideDeadzoneGivesZero()
        {
            var s = new PointerStickLogic();
            s.Update(true, Vector2.zero, Radius);
            s.Update(true, new Vector2(5f, 0f), Radius);
            Assert.AreEqual(Vector2.zero, s.Move);
        }

        [Test]
        public void MoveMagnitudeNeverExceedsOne()
        {
            var s = new PointerStickLogic();
            s.Update(true, Vector2.zero, Radius);
            s.Update(true, new Vector2(900f, 1200f), Radius);
            Assert.LessOrEqual(s.Move.magnitude, 1f + 1e-4f);
            Assert.AreEqual(1f, s.Move.magnitude, 1e-3f);
        }

        [Test]
        public void OriginFollowsFingerSoReversingIsImmediate()
        {
            var s = new PointerStickLogic();
            s.Update(true, Vector2.zero, Radius);
            s.Update(true, new Vector2(500f, 0f), Radius);      // far right: origin dragged to x = 400
            s.Update(true, new Vector2(300f, 0f), Radius);      // origin was dragged to x = 400, so this is a full-radius reversal
            Assert.AreEqual(-1f, s.Move.x, 1e-3f);
        }

        [Test]
        public void ReleaseResetsAndNextPressStartsNewOrigin()
        {
            var s = new PointerStickLogic();
            s.Update(true, Vector2.zero, Radius);
            s.Update(true, new Vector2(80f, 0f), Radius);
            s.Update(false, new Vector2(80f, 0f), Radius);
            Assert.AreEqual(Vector2.zero, s.Move);
            s.Update(true, new Vector2(10f, 10f), Radius);
            Assert.AreEqual(new Vector2(10f, 10f), s.Origin);
        }

        [Test]
        public void InvalidRadiusIsTreatedAsReleased()
        {
            var s = new PointerStickLogic();
            s.Update(true, Vector2.zero, 0f);
            Assert.IsFalse(s.Active);
            Assert.AreEqual(Vector2.zero, s.Move);
        }
    }
}
