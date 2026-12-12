using UnityEngine;

namespace MutationSurvivor.Gameplay.Player
{
    /// <summary>
    /// Animation hook: pushes runtime state into Animator parameters. Optional and null-safe: with no Animator or
    /// no controller it disables itself. No final art exists yet. Expected parameters (all optional):
    /// float MoveSpeed (units/second), float FacingX, float FacingY, bool IsDashing.
    /// </summary>
    public sealed class PlayerAnimationBridge : MonoBehaviour
    {
        public const string MoveSpeedParam = "MoveSpeed";
        public const string FacingXParam = "FacingX";
        public const string FacingYParam = "FacingY";
        public const string IsDashingParam = "IsDashing";

        private static readonly int MoveSpeedHash = Animator.StringToHash(MoveSpeedParam);
        private static readonly int FacingXHash = Animator.StringToHash(FacingXParam);
        private static readonly int FacingYHash = Animator.StringToHash(FacingYParam);
        private static readonly int IsDashingHash = Animator.StringToHash(IsDashingParam);

        [SerializeField] private Animator animator;

        private PlayerRuntimeState _state;
        private bool _hasSpeed, _hasFacingX, _hasFacingY, _hasDashing;

        public void Initialize(PlayerRuntimeState state)
        {
            _state = state;
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (animator == null || animator.runtimeAnimatorController == null)
            {
                enabled = false;
                return;
            }

            foreach (var p in animator.parameters) // allocates once, at setup
            {
                if (p.nameHash == MoveSpeedHash) _hasSpeed = true;
                else if (p.nameHash == FacingXHash) _hasFacingX = true;
                else if (p.nameHash == FacingYHash) _hasFacingY = true;
                else if (p.nameHash == IsDashingHash) _hasDashing = true;
            }
        }

        private void LateUpdate()
        {
            if (_state == null || animator == null) return;
            if (_hasSpeed) animator.SetFloat(MoveSpeedHash, _state.Speed);
            if (_hasFacingX) animator.SetFloat(FacingXHash, _state.Facing.x);
            if (_hasFacingY) animator.SetFloat(FacingYHash, _state.Facing.y);
            if (_hasDashing) animator.SetBool(IsDashingHash, _state.IsDashing);
        }
    }
}
