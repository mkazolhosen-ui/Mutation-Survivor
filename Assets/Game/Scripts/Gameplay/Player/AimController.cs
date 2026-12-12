using UnityEngine;

namespace MutationSurvivor.Gameplay.Player
{
    public enum AimSource { None, Pointer, Stick }

    /// <summary>
    /// Decides whether the player is aiming manually or leaving aim to auto-target (the targeting system itself is
    /// workstream 3 later work). Pointer: engages when the pointer moves, returns to auto after a timeout of no
    /// movement. Stick (touch): manual while held, auto immediately on release. Pass SCALED delta time so
    /// the timeout does not run while the game is frozen. All values Proposed placeholder.
    /// </summary>
    public sealed class AimController
    {
        /// <summary>Stick magnitude (0..1) below which the stick counts as released. Proposed placeholder.</summary>
        public const float StickDeadzone = 0.25f;

        private readonly PlayerRuntimeState _state;
        private Vector2 _lastPointer;
        private bool _hasPointer;
        private float _timer;

        public AimController(PlayerRuntimeState state)
        {
            _state = state ?? throw new System.ArgumentNullException(nameof(state));
        }

        public bool IsManual { get; private set; }
        public AimSource Source { get; private set; }

        public void Tick(float dt, Vector2 pointerScreenPosition, Vector2 stickDirection)
        {
            float threshold = _state.PointerMoveThresholdPixels;
            bool pointerMoved = false;
            if (!_hasPointer)
            {
                // First sample only records the position, so the initial cursor location does not engage manual aim.
                _lastPointer = pointerScreenPosition;
                _hasPointer = true;
            }
            else if ((pointerScreenPosition - _lastPointer).sqrMagnitude > threshold * threshold)
            {
                _lastPointer = pointerScreenPosition;
                pointerMoved = true;
            }

            if (pointerMoved)
            {
                _timer = _state.ManualAimTimeout;
                IsManual = true;
                Source = AimSource.Pointer;
            }
            else if (Source == AimSource.Pointer)
            {
                _timer -= dt;
                if (_timer <= 0f)
                {
                    IsManual = false;
                    Source = AimSource.None;
                }
            }

            if (stickDirection.sqrMagnitude >= StickDeadzone * StickDeadzone)
            {
                IsManual = true;
                Source = AimSource.Stick;
            }
            else if (Source == AimSource.Stick)
            {
                IsManual = false;
                Source = AimSource.None;
            }
        }
    }
}
