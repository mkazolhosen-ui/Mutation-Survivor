using System;
using UnityEngine;

namespace MutationSurvivor.Inputs
{
    /// <summary>
    /// Touch implementation of <see cref="IPlayerInput"/>. Contract (owner-selected, Chat 2): landscape; left virtual
    /// stick = analog Move; right virtual stick = manual aim direction (release returns to auto-target); a separate
    /// Dash button. The visual UI is a later milestone and will call the Set*/PressDash methods. Nothing here reads devices.
    /// </summary>
    public sealed class TouchPlayerInput : IPlayerInput
    {
        private readonly Func<int> _frame;
        private Vector2 _move;
        private Vector2 _aimDirection;
        private int _dashFrame = -1;
        private int _pauseFrame = -1;

        /// <param name="frameSource">Frame counter, injectable for tests. Defaults to Time.frameCount.</param>
        public TouchPlayerInput(Func<int> frameSource = null)
        {
            _frame = frameSource ?? (() => Time.frameCount);
        }

        public Vector2 Move => _move;
        public Vector2 AimDirection => _aimDirection;
        public Vector2 AimScreenPosition => Vector2.zero;
        public bool DashPressedThisFrame => _dashFrame == _frame();
        public bool PausePressedThisFrame => _pauseFrame == _frame();

        public void SetMove(Vector2 value) => _move = Vector2.ClampMagnitude(value, 1f);
        public void SetAimDirection(Vector2 value) => _aimDirection = Vector2.ClampMagnitude(value, 1f);
        public void PressDash() => _dashFrame = _frame();
        public void PressPause() => _pauseFrame = _frame();
    }
}
