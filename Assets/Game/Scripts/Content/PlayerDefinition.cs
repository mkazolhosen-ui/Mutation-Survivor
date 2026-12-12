using System.Collections.Generic;
using UnityEngine;

namespace MutationSurvivor.Content
{
    /// <summary>
    /// Authored, immutable-at-runtime tunables for the player controller (workstream 3, Chat 2).
    /// ALL NUMBERS ARE "Proposed / placeholder, not approved balance". Units are stated per field.
    /// Mutable per-run values live in <see cref="Gameplay.Player.PlayerRuntimeState"/>, copied from this asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Mutation Survivor/Player Definition", fileName = "PlayerDefinition")]
    public sealed class PlayerDefinition : DefinitionBase
    {
        [Header("Movement (Proposed placeholder, not approved balance)")]
        [SerializeField, Tooltip("Maximum move speed, world units per second.")]
        private float moveSpeed = 6f;

        [SerializeField, Tooltip("Seconds to accelerate from rest to full speed. 0 = instant.")]
        private float accelTime = 0.08f;

        [SerializeField, Tooltip("Seconds to decelerate from full speed to rest. 0 = instant.")]
        private float decelTime = 0.06f;

        [Header("Dash (Proposed placeholder; baseline action, Dash Glands redesign Pending)")]
        [SerializeField, Tooltip("Total dash distance, world units.")]
        private float dashDistance = 3f;

        [SerializeField, Tooltip("Dash duration, seconds. Dash speed = distance / duration.")]
        private float dashDuration = 0.15f;

        [SerializeField, Tooltip("Seconds after a dash ENDS before the next dash is allowed.")]
        private float dashCooldown = 1.5f;

        [SerializeField, Tooltip("Invulnerable flag is raised for the dash duration. Damage resolution is NOT implemented yet; this only exposes the flag.")]
        private bool dashInvulnerable = true;

        [Header("Manual aim (Proposed placeholder)")]
        [SerializeField, Tooltip("Seconds without significant pointer movement before aim returns to auto-target.")]
        private float manualAimTimeout = 1.5f;

        [SerializeField, Tooltip("Pointer movement, in screen pixels, that counts as 'moved' and engages manual aim.")]
        private float pointerMoveThresholdPixels = 4f;

        [Header("Placeholder visuals")]
        [SerializeField, Tooltip("Collider/sprite radius, world units.")]
        private float radius = 0.5f;

        [SerializeField] private Color tint = new Color(0.4f, 0.9f, 0.6f, 1f);

        public float MoveSpeed => moveSpeed;
        public float AccelTime => accelTime;
        public float DecelTime => decelTime;
        public float DashDistance => dashDistance;
        public float DashDuration => dashDuration;
        public float DashCooldown => dashCooldown;
        public bool DashInvulnerable => dashInvulnerable;
        public float ManualAimTimeout => manualAimTimeout;
        public float PointerMoveThresholdPixels => pointerMoveThresholdPixels;
        public float Radius => radius;
        public Color Tint => tint;

        public override void Validate(List<string> errors)
        {
            if (string.IsNullOrEmpty(Id)) errors.Add(name + ": Id is empty.");
            if (!(moveSpeed > 0f)) errors.Add(name + ": moveSpeed must be > 0 (units/second).");
            if (!(accelTime >= 0f)) errors.Add(name + ": accelTime must be >= 0 (seconds).");
            if (!(decelTime >= 0f)) errors.Add(name + ": decelTime must be >= 0 (seconds).");
            if (!(dashDistance > 0f)) errors.Add(name + ": dashDistance must be > 0 (units).");
            if (!(dashDuration > 0f)) errors.Add(name + ": dashDuration must be > 0 (seconds).");
            if (!(dashCooldown >= 0f)) errors.Add(name + ": dashCooldown must be >= 0 (seconds).");
            if (!(manualAimTimeout >= 0f)) errors.Add(name + ": manualAimTimeout must be >= 0 (seconds).");
            if (!(pointerMoveThresholdPixels >= 0f)) errors.Add(name + ": pointerMoveThresholdPixels must be >= 0 (pixels).");
            if (!(radius > 0f)) errors.Add(name + ": radius must be > 0 (units).");
        }
    }
}
