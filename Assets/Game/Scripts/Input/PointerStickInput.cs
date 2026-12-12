using UnityEngine;
using UnityEngine.InputSystem;

namespace MutationSurvivor.Inputs
{
    /// <summary>
    /// Mouse and touch <see cref="IPlayerInput"/>: press and drag anywhere to move (floating stick, <see cref="PointerStickLogic"/>).
    /// Brotato-style control: movement only, aim is automatic (P47). Right mouse button = dash on desktop; touch dash needs
    /// an on-screen button (later UI milestone, will use <see cref="TouchPlayerInput"/>). Reads the Input System
    /// Pointer device (mouse or touchscreen, whichever was used last); sampled at most once per frame.
    /// Known limitation: the placeholder IMGUI HUD buttons also start a drag when clicked; fixed when the HUD moves to uGUI.
    /// </summary>
    public sealed class PointerStickInput : IPlayerInput
    {
        /// <summary>Full-speed drag distance as a fraction of the shorter screen side. Proposed placeholder.</summary>
        public const float RadiusScreenFraction = 0.12f;

        private readonly PointerStickLogic _logic = new PointerStickLogic();
        private int _sampledFrame = -1;

        public Vector2 Move
        {
            get { Sample(); return _logic.Move; }
        }

        public Vector2 AimScreenPosition => Vector2.zero;

        public bool DashPressedThisFrame => Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;

        public bool PausePressedThisFrame => false;

        private void Sample()
        {
            int frame = Time.frameCount;
            if (frame == _sampledFrame) return;
            _sampledFrame = frame;

            Pointer pointer = Pointer.current;
            if (pointer == null)
            {
                _logic.Update(false, Vector2.zero, 1f);
                return;
            }

            // Right button is reserved for dash, so only the primary press drives the stick.
            bool pressed = pointer is Mouse mouse ? mouse.leftButton.isPressed : pointer.press.isPressed;
            float radius = Mathf.Min(Screen.width, Screen.height) * RadiusScreenFraction;
            _logic.Update(pressed, pointer.position.ReadValue(), radius);
        }
    }
}
