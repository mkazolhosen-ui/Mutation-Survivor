using MutationSurvivor.Gameplay.Planar;
using MutationSurvivor.Gameplay.Player;
using UnityEngine;

namespace MutationSurvivor.Presentation
{
    /// <summary>
    /// Presentation adapter: turns the <c>Visual</c> child toward the planar facing (P27, no root motion). It reads
    /// <see cref="PlayerRuntimeState.Facing"/> and never writes gameplay state, so gameplay stays independent of the
    /// model. Convention (P35, Proposed): the model's rest pose faces +Z, so planar facing (x, y) maps to world
    /// direction (x, 0, y). Presentation height (hover, jump visuals) would also live on the Visual child, never on the body.
    /// </summary>
    public sealed class PlayerVisualAdapter : MonoBehaviour
    {
        [SerializeField] private Transform visual;

        private PlayerRuntimeState _state;

        public void Initialize(PlayerRuntimeState state)
        {
            _state = state;
        }

        private void LateUpdate()
        {
            if (_state == null || visual == null) return;
            Vector2 facing = _state.Facing;
            if (facing.sqrMagnitude < 1e-6f) return;
            visual.rotation = Quaternion.LookRotation(GroundPlane.ToWorld(facing), Vector3.up);
        }
    }
}
