using UnityEngine;

namespace MutationSurvivor.Inputs
{
    /// <summary>
    /// Device-independent player intent. Gameplay consumes this interface only, never devices or
    /// InputAction directly. Keyboard/mouse is implemented by InputActionsPlayerInput; touch is implemented by
    /// <see cref="TouchPlayerInput"/> (fed by a future virtual-control UI) and can be merged with
    /// <see cref="CompositePlayerInput"/>. Automatic targeting does not use this interface: it is a gameplay system.
    /// </summary>
    public interface IPlayerInput
    {
        /// <summary>Movement intent, magnitude clamped to [0,1] (analog on touch, normalized on keyboard). Not scaled by speed.</summary>
        Vector2 Move { get; }

        /// <summary>Pointer position in screen pixels (mouse or touch). Convert to world space with the game camera.</summary>
        Vector2 AimScreenPosition { get; }

        bool DashPressedThisFrame { get; }

        bool PausePressedThisFrame { get; }

        /// <summary>
        /// Stick-style aim direction (touch right stick), magnitude [0,1]. Zero when released. Default member so
        /// existing implementers stay valid: keyboard/mouse reports zero.
        /// </summary>
        Vector2 AimDirection => Vector2.zero;
    }
}
