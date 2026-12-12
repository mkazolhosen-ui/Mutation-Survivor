using MutationSurvivor.Gameplay.Planar;
using NUnit.Framework;
using UnityEngine;

namespace MutationSurvivor.Tests
{
    public class GroundPlaneTests
    {
        [Test]
        public void ToWorldMapsPlanarYToWorldZAndKeepsGroundHeight()
        {
            Vector3 world = GroundPlane.ToWorld(new Vector2(3f, 4f));
            Assert.AreEqual(new Vector3(3f, 0f, 4f), world);
        }

        [Test]
        public void ToWorldAcceptsAPresentationHeight()
        {
            Assert.AreEqual(1.5f, GroundPlane.ToWorld(Vector2.zero, 1.5f).y, 1e-6f);
        }

        [Test]
        public void ToPlanarDropsHeight()
        {
            Assert.AreEqual(new Vector2(-2f, 7f), GroundPlane.ToPlanar(new Vector3(-2f, 99f, 7f)));
        }

        [Test]
        public void ConversionRoundTrips()
        {
            var planar = new Vector2(1.25f, -8.5f);
            Assert.AreEqual(planar, GroundPlane.ToPlanar(GroundPlane.ToWorld(planar)));
        }

        [Test]
        public void PlanarDistanceIgnoresHeight()
        {
            float d = GroundPlane.PlanarDistance(new Vector3(0f, 0f, 0f), new Vector3(3f, 100f, 4f));
            Assert.AreEqual(5f, d, 1e-5f);
            Assert.AreEqual(25f, GroundPlane.PlanarSqrDistance(new Vector3(0f, 0f, 0f), new Vector3(3f, -50f, 4f)), 1e-4f);
        }

        [Test]
        public void PlanarDistanceDiffersFromFullThreeDDistanceWhenHeightDiffers()
        {
            var a = new Vector3(0f, 0f, 0f);
            var b = new Vector3(3f, 4f, 0f);
            Assert.AreEqual(3f, GroundPlane.PlanarDistance(a, b), 1e-5f);
            Assert.AreEqual(5f, Vector3.Distance(a, b), 1e-5f);
        }

        [Test]
        public void RayStraightDownHitsBelowItsOrigin()
        {
            Assert.IsTrue(GroundPlane.TryIntersectRay(new Vector3(2f, 20f, -3f), Vector3.down, out Vector2 hit));
            Assert.AreEqual(new Vector2(2f, -3f), hit);
        }

        [Test]
        public void AngledRayHitsAtTheExpectedPlanarPoint()
        {
            // From (0, 10, 0) along (1, -1, 0): reaches Y = 0 after t = 10, at x = 10.
            Assert.IsTrue(GroundPlane.TryIntersectRay(new Vector3(0f, 10f, 0f), new Vector3(1f, -1f, 0f), out Vector2 hit));
            Assert.AreEqual(10f, hit.x, 1e-4f);
            Assert.AreEqual(0f, hit.y, 1e-4f);
        }

        [Test]
        public void RayParallelToThePlaneDoesNotHit()
        {
            Assert.IsFalse(GroundPlane.TryIntersectRay(new Vector3(0f, 5f, 0f), Vector3.right, out _));
        }

        [Test]
        public void RayPointingAwayFromThePlaneDoesNotHit()
        {
            Assert.IsFalse(GroundPlane.TryIntersectRay(new Vector3(0f, 5f, 0f), Vector3.up, out _));
        }

        [Test]
        public void RayFromBelowPointingUpHits()
        {
            Assert.IsTrue(GroundPlane.TryIntersectRay(new Vector3(1f, -5f, 2f), Vector3.up, out Vector2 hit));
            Assert.AreEqual(new Vector2(1f, 2f), hit);
        }

        [Test]
        public void RayOriginatingOnThePlaneHitsAtItsOwnPosition()
        {
            Assert.IsTrue(GroundPlane.TryIntersectRay(new Vector3(4f, 0f, 6f), new Vector3(0.3f, -1f, 0.2f), out Vector2 hit));
            Assert.AreEqual(new Vector2(4f, 6f), hit);
        }

        [Test]
        public void RayOverloadMatchesComponentOverload()
        {
            var ray = new Ray(new Vector3(1f, 8f, 1f), new Vector3(0.5f, -1f, -0.25f));
            Assert.IsTrue(GroundPlane.TryIntersectRay(ray, out Vector2 a));
            Assert.IsTrue(GroundPlane.TryIntersectRay(ray.origin, ray.direction, out Vector2 b));
            Assert.AreEqual(a, b);
        }

        [Test]
        public void ANonZeroPlaneHeightIsHonoured()
        {
            Assert.IsTrue(GroundPlane.TryIntersectRay(new Vector3(0f, 10f, 0f), Vector3.down, out Vector2 hit, 4f));
            Assert.AreEqual(Vector2.zero, hit);
            Assert.IsFalse(GroundPlane.TryIntersectRay(new Vector3(0f, 2f, 0f), Vector3.down, out _, 4f), "plane at 4 is behind an origin at 2 looking down");
        }
    }
}
