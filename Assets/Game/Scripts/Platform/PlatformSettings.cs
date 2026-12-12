using UnityEngine;

namespace MutationSurvivor.Platform
{
    /// <summary>
    /// Runtime platform adjustments kept in one place. The frame-rate values are the approved performance GOALS
    /// (P32, 2026-12-09), not guarantees, and must be validated on target hardware: Windows 60 FPS, Android stable
    /// 30 FPS as the minimum, Web 30 FPS (WebGL frame pacing belongs to the browser, so it is not overridden).
    /// No triangle, draw-call or memory budget exists yet (Unresolved until profiling).
    /// Note: on desktop, Application.targetFrameRate is ignored while V-Sync is on (the template's Medium and higher
    /// quality levels enable it); mobile always follows the display, so 30 FPS on Android is validated on a device.
    /// </summary>
    public static class PlatformSettings
    {
        public const int WindowsTargetFrameRate = 60;
        public const int AndroidTargetFrameRate = 30;

        /// <summary>Value for <see cref="Application.targetFrameRate"/> on a platform; -1 means do not override.</summary>
        public static int TargetFrameRateFor(RuntimePlatform platform)
        {
            switch (platform)
            {
                case RuntimePlatform.WebGLPlayer: return -1;
                case RuntimePlatform.Android: return AndroidTargetFrameRate;
                default: return WindowsTargetFrameRate;
            }
        }

        public static void Apply()
        {
#if UNITY_ANDROID
            Application.targetFrameRate = AndroidTargetFrameRate;
#elif !UNITY_WEBGL
            // WebGL frame pacing is driven by the browser's requestAnimationFrame; do not override it.
            Application.targetFrameRate = WindowsTargetFrameRate;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
#endif
        }
    }
}
