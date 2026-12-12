using MutationSurvivor.Presentation;
using NUnit.Framework;
using UnityEngine;

namespace MutationSurvivor.Tests
{
    public class CameraFitTests
    {
        private const float W = 20f;
        private const float H = 11.25f;

        [Test]
        public void ReferenceAspectShowsExactlyReferenceHeight()
        {
            Assert.AreEqual(H / 2f, CameraFit.OrthographicSize(W, H, W / H), 1e-4f);
        }

        [Test]
        public void WiderScreenIsHeightDriven()
        {
            Assert.AreEqual(H / 2f, CameraFit.OrthographicSize(W, H, 21f / 9f), 1e-4f);
        }

        [Test]
        public void NarrowerScreenIsWidthDrivenAndKeepsFullWidthVisible()
        {
            float aspect = 4f / 3f;
            float size = CameraFit.OrthographicSize(W, H, aspect);
            Assert.AreEqual(W / 2f / aspect, size, 1e-4f);
            Assert.GreaterOrEqual(size * 2f * aspect, W - 1e-3f);
        }

        [Test]
        public void PortraitScreenStillShowsFullReferenceWidth()
        {
            float aspect = 9f / 16f;
            float size = CameraFit.OrthographicSize(W, H, aspect);
            Assert.GreaterOrEqual(size * 2f * aspect, W - 1e-3f);
        }

        [Test]
        public void InvalidAspectFallsBackToHeight()
        {
            Assert.AreEqual(H / 2f, CameraFit.OrthographicSize(W, H, 0f), 1e-4f);
        }

        // ---- 2.5D additions: configurable orthographic size and the overhead pose (P19) ----

        [Test]
        public void ExplicitOrthographicSizeOverridesTheFit()
        {
            Assert.AreEqual(7f, FixedTopDownCamera.ComputeSize(W, H, 7f, 16f / 9f), 1e-5f);
            Assert.AreEqual(7f, FixedTopDownCamera.ComputeSize(W, H, 7f, 4f / 3f), 1e-5f);
        }

        [Test]
        public void ZeroOverrideFitsTheReferenceArea()
        {
            Assert.AreEqual(CameraFit.OrthographicSize(W, H, 4f / 3f), FixedTopDownCamera.ComputeSize(W, H, 0f, 4f / 3f), 1e-5f);
        }

        [Test]
        public void OverheadPoseLooksStraightDownWithScreenUpAsPlusZAndRightAsPlusX()
        {
            Quaternion rotation = FixedTopDownCamera.PoseRotation;
            Assert.AreEqual(new Vector3(0f, 20f, 0f), FixedTopDownCamera.PoseOrigin);
            Assert.AreEqual(0f, Vector3.Distance(Vector3.down, rotation * Vector3.forward), 1e-5f, "forward must be straight down");
            Assert.AreEqual(0f, Vector3.Distance(Vector3.forward, rotation * Vector3.up), 1e-5f, "screen up must be +Z");
            Assert.AreEqual(0f, Vector3.Distance(Vector3.right, rotation * Vector3.right), 1e-5f, "screen right must be +X");
        }
    }
}
