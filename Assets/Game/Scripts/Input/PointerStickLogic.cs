using UnityEngine;

namespace MutationSurvivor.Inputs
{
    /// <summary>
    /// Floating drag-stick math (pure C#, no device access). Press anywhere: that point becomes the stick origin.
    /// Drag: Move = offset / radius, clamped to magnitude 1. Dragging past the radius drags the origin along
    /// (floating joystick, as on mobile survivor games), so reversing direction is immediate. Release: Move is zero.
    /// Radius and deadzone are Proposed placeholders (P47).
    /// </summary>
    public sealed class PointerStickLogic
    {
        /// <summary>Fraction of the radius below which the stick counts as centred. Proposed placeholder.</summary>
        public const float DeadzoneFraction = 0.1f;

        public bool Active { get; private set; }
        public Vector2 Origin { get; private set; }
        public Vector2 Move { get; private set; }

        /// <param name="isPressed">Pointer button or finger is down this frame.</param>
        /// <param name="position">Pointer position in screen pixels.</param>
        /// <param name="radiusPixels">Drag distance that gives full speed. Must be > 0.</param>
        public void Update(bool isPressed, Vector2 position, float radiusPixels)
        {
            if (!isPressed || radiusPixels <= 0f)
            {
                Active = false;
                Move = Vector2.zero;
                return;
            }

            if (!Active)
            {
                Active = true;
                Origin = position;
            }

            Vector2 offset = position - Origin;
            float length = offset.magnitude;
            if (length > radiusPixels)
            {
                Origin = position - offset / length * radiusPixels; // floating origin follows the finger
                offset = position - Origin;
                length = radiusPixels;
            }

            Move = length < radiusPixels * DeadzoneFraction ? Vector2.zero : Vector2.ClampMagnitude(offset / radiusPixels, 1f);
        }
    }
}
