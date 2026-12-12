using UnityEngine;

namespace MutationSurvivor.Gameplay.Player
{
    /// <summary>
    /// Dash timing, cooldown and direction rules as plain C#. Cooldown starts when the dash ENDS
    /// (Proposed placeholder). Tick it once per physics step. Exposes an invulnerability FLAG only.
    /// </summary>
    public sealed class DashController
    {
        private const float Epsilon = 1e-5f;
        private readonly PlayerRuntimeState _state;
        private Vector2 _direction;
        private float _elapsed;

        public DashController(PlayerRuntimeState state)
        {
            _state = state ?? throw new System.ArgumentNullException(nameof(state));
        }

        public bool IsDashing => _state.IsDashing;
        public bool IsReady => !_state.IsDashing && _state.DashCooldownRemaining <= Epsilon && _state.DashDuration > 0f;

        /// <summary>Starts a dash. Direction: move input, else facing, else right. Returns false if not ready.</summary>
        public bool TryStart(Vector2 moveInput, Vector2 facing)
        {
            if (!IsReady) return false;

            if (moveInput.sqrMagnitude > 1e-4f) _direction = moveInput.normalized;
            else if (facing.sqrMagnitude > 1e-4f) _direction = facing.normalized;
            else _direction = Vector2.right;

            _elapsed = 0f;
            _state.IsDashing = true;
            _state.IsInvulnerable = _state.DashInvulnerable;
            return true;
        }

        /// <summary>
        /// Advances by <paramref name="dt"/>. Returns the dash velocity to apply for this step (zero when not dashing).
        /// The final step is scaled so total travelled distance equals DashDistance exactly.
        /// </summary>
        public Vector2 Tick(float dt)
        {
            if (!_state.IsDashing)
            {
                if (_state.DashCooldownRemaining > 0f)
                    _state.DashCooldownRemaining = Mathf.Max(0f, _state.DashCooldownRemaining - dt);
                return Vector2.zero;
            }

            float remaining = _state.DashDuration - _elapsed;
            float used = Mathf.Min(dt, remaining);
            _elapsed += used;
            float speed = _state.DashDistance / _state.DashDuration;
            Vector2 velocity = dt > 0f ? _direction * (speed * (used / dt)) : Vector2.zero;

            if (_elapsed >= _state.DashDuration - Epsilon)
            {
                _state.IsDashing = false;
                _state.IsInvulnerable = false;
                _state.DashCooldownRemaining = _state.DashCooldown;
            }
            return velocity;
        }
    }
}
