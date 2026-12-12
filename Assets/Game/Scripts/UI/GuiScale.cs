using UnityEngine;

namespace MutationSurvivor.UI
{
    /// <summary>
    /// Shared IMGUI scaling for placeholder UI. Each OnGUI calls Begin() first, which sets GUI.matrix,
    /// so no component depends on matrix state left behind by another one.
    /// Factor is height/720 clamped to [1.5, 3] so text stays readable in small Game views and the Editor.
    /// </summary>
    public static class GuiScale
    {
        public const float ReferenceHeight = 720f;
        public const float MinFactor = 1.5f;
        public const float MaxFactor = 3f;

        public static float Factor => Mathf.Clamp(Screen.height / ReferenceHeight, MinFactor, MaxFactor);

        /// <summary>Width/height in scaled GUI units, valid after Begin().</summary>
        public static float Width => Screen.width / Factor;
        public static float Height => Screen.height / Factor;

        public static void Begin()
        {
            float s = Factor;
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
        }
    }
}
