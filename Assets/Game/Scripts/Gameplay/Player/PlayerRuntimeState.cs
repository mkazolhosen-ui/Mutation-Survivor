using MutationSurvivor.Content;
using UnityEngine;

namespace MutationSurvivor.Gameplay.Player
{
    /// <summary>
    /// Plain C# mutable per-run player state. Tunables are COPIED from <see cref="PlayerDefinition"/> so upgrades
    /// and mutations can modify them later without touching the shared asset. Status fields are written by
    /// <see cref="PlayerController"/> and its helpers and read by presentation (animation, HUD).
    /// </summary>
    public sealed class PlayerRuntimeState
    {
        // Tunables (copied; units as in PlayerDefinition).
        public float MoveSpeed;
        public float AccelTime;
        public float DecelTime;
        public float DashDistance;
        public float DashDuration;
        public float DashCooldown;
        public bool DashInvulnerable;
        public float ManualAimTimeout;
        public float PointerMoveThresholdPixels;

        // Status.
        /// <summary>Walking velocity in units/second (excludes dash).</summary>
        public Vector2 Velocity;
        /// <summary>Actual speed applied to the body this physics step, units/second (includes dash).</summary>
        public float Speed;
        /// <summary>Manual aim direction if manual, otherwise last non-zero move direction.</summary>
        public Vector2 Facing = Vector2.right;
        public bool IsDashing;
        /// <summary>True while a dash with invulnerability is active. Only a flag: damage resolution is not built yet.</summary>
        public bool IsInvulnerable;
        public float DashCooldownRemaining;
        public bool IsManualAim;
        public Vector2 ManualAimDirection;
        public Vector2 ManualAimWorldPoint;

        public PlayerRuntimeState(PlayerDefinition definition)
        {
            if (definition == null) throw new System.ArgumentNullException(nameof(definition));
            MoveSpeed = definition.MoveSpeed;
            AccelTime = definition.AccelTime;
            DecelTime = definition.DecelTime;
            DashDistance = definition.DashDistance;
            DashDuration = definition.DashDuration;
            DashCooldown = definition.DashCooldown;
            DashInvulnerable = definition.DashInvulnerable;
            ManualAimTimeout = definition.ManualAimTimeout;
            PointerMoveThresholdPixels = definition.PointerMoveThresholdPixels;
        }
    }
}
