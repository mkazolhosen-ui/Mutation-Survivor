using MutationSurvivor.Platform;
using NUnit.Framework;
using UnityEngine;

namespace MutationSurvivor.Tests
{
    public class PlatformSettingsTests
    {
        [Test]
        public void AndroidGoalIsThirtyNotSixty() => Assert.AreEqual(30, PlatformSettings.TargetFrameRateFor(RuntimePlatform.Android));

        [Test]
        public void WindowsGoalIsSixty() => Assert.AreEqual(60, PlatformSettings.TargetFrameRateFor(RuntimePlatform.WindowsPlayer));

        [Test]
        public void WebGlFrameRateIsNotOverridden() => Assert.AreEqual(-1, PlatformSettings.TargetFrameRateFor(RuntimePlatform.WebGLPlayer));
    }
}
