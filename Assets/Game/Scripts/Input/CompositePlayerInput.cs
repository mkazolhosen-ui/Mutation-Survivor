using UnityEngine;

namespace MutationSurvivor.Inputs
{
    /// <summary>
    /// Merges two input sources (e.g. keyboard/mouse + touch). Move and AimDirection take whichever source has the
    /// larger magnitude; buttons are OR-ed; pointer position comes from the primary source.
    /// Not wired into the Arena yet: no touch UI exists.
    /// </summary>
    public sealed class CompositePlayerInput : IPlayerInput
    {
        private readonly IPlayerInput _primary;
        private readonly IPlayerInput _secondary;

        public CompositePlayerInput(IPlayerInput primary, IPlayerInput secondary)
        {
            _primary = primary ?? throw new System.ArgumentNullException(nameof(primary));
            _secondary = secondary ?? throw new System.ArgumentNullException(nameof(secondary));
        }

        public Vector2 Move => Larger(_primary.Move, _secondary.Move);
        public Vector2 AimDirection => Larger(_primary.AimDirection, _secondary.AimDirection);
        public Vector2 AimScreenPosition => _primary.AimScreenPosition;
        public bool DashPressedThisFrame => _primary.DashPressedThisFrame || _secondary.DashPressedThisFrame;
        public bool PausePressedThisFrame => _primary.PausePressedThisFrame || _secondary.PausePressedThisFrame;

        private static Vector2 Larger(Vector2 a, Vector2 b) => b.sqrMagnitude > a.sqrMagnitude ? b : a;
    }
}
