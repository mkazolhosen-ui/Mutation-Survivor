using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MutationSurvivor.Inputs
{
    /// <summary>
    /// Input System-backed <see cref="IPlayerInput"/> using the "Gameplay" map of the controls asset.
    /// It works on an instantiated copy of the asset, so enabling/disabling never mutates the shared asset.
    /// Must be polled from Update (not FixedUpdate) for the *PressedThisFrame members.
    /// </summary>
    public sealed class InputActionsPlayerInput : IPlayerInput, IDisposable
    {
        public const string MapName = "Gameplay";
        public const string MoveAction = "Move";
        public const string AimPositionAction = "AimPosition";
        public const string DashAction = "Dash";
        public const string PauseAction = "Pause";

        private readonly InputActionAsset _asset;
        private readonly InputActionMap _map;
        private readonly InputAction _move;
        private readonly InputAction _aim;
        private readonly InputAction _dash;
        private readonly InputAction _pause;

        public InputActionsPlayerInput(InputActionAsset source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            _asset = UnityEngine.Object.Instantiate(source);
            _map = _asset.FindActionMap(MapName, true);
            _move = _map.FindAction(MoveAction, true);
            _aim = _map.FindAction(AimPositionAction, true);
            _dash = _map.FindAction(DashAction, true);
            _pause = _map.FindAction(PauseAction, true);
        }

        public Vector2 Move => Vector2.ClampMagnitude(_move.ReadValue<Vector2>(), 1f);
        public Vector2 AimScreenPosition => _aim.ReadValue<Vector2>();
        public bool DashPressedThisFrame => _dash.WasPressedThisFrame();
        public bool PausePressedThisFrame => _pause.WasPressedThisFrame();

        public void Enable() => _map.Enable();
        public void Disable() => _map.Disable();

        public void Dispose()
        {
            _map.Disable();
            if (Application.isPlaying) UnityEngine.Object.Destroy(_asset);
            else UnityEngine.Object.DestroyImmediate(_asset);
        }
    }
}
