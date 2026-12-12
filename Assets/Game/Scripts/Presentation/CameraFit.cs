using UnityEngine;

namespace MutationSurvivor.Presentation
{
    /// <summary>Pure math for fitting a fixed reference area into any screen aspect ratio.</summary>
    public static class CameraFit
    {
        /// <summary>
        /// Orthographic size (half of visible height) such that the whole reference area is visible.
        /// Wider screens (aspect larger than the reference) are height-driven and show extra width;
        /// narrower screens are width-driven and show extra height.
        /// </summary>
        public static float OrthographicSize(float referenceWidth, float referenceHeight, float screenAspect)
        {
            float heightDriven = referenceHeight * 0.5f;
            if (screenAspect <= 0f) return heightDriven;
            float widthDriven = referenceWidth * 0.5f / screenAspect;
            return Mathf.Max(heightDriven, widthDriven);
        }
    }
}
