using UnityEngine;

namespace MutationSurvivor.Gameplay.Player
{
    /// <summary>Pure movement math (no MonoBehaviour, no allocations). EditMode-testable.</summary>
    public static class PlayerMovementModel
    {
        private const float InputEpsilonSqr = 1e-4f;

        /// <summary>
        /// Advances <paramref name="current"/> velocity toward the input-driven target.
        /// Input magnitude is clamped to 1 (diagonals never exceed full speed; analog input scales speed).
        /// Acceleration/deceleration times of 0 mean instant.
        /// </summary>
        public static Vector2 Step(Vector2 current, Vector2 input, float maxSpeed, float accelTime, float decelTime, float dt)
        {
            Vector2 clamped = Vector2.ClampMagnitude(input, 1f);
            Vector2 target = clamped * maxSpeed;
            bool hasInput = clamped.sqrMagnitude > InputEpsilonSqr;
            float time = hasInput ? accelTime : decelTime;
            if (time <= 0f) return target;
            float maxDelta = (maxSpeed / time) * dt;
            return Vector2.MoveTowards(current, target, maxDelta);
        }
    }
}
