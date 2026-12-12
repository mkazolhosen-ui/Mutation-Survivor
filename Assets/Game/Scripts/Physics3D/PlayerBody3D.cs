using MutationSurvivor.Gameplay.Planar;
using MutationSurvivor.Gameplay.Player;
using MutationSurvivor.Inputs;
using MutationSurvivor.Presentation;
using UnityEngine;

namespace MutationSurvivor.Physics3D
{
    /// <summary>
    /// 3D physics adapter for the player (replaces the Rigidbody2D PlayerController; written fresh, not converted, P34).
    /// Consumes <see cref="IPlayerInput"/> only. Input is polled in Update (the dash press is latched); all movement is
    /// applied in FixedUpdate through a Rigidbody (single physics authority). While the game is frozen
    /// (Time.timeScale == 0, set only by TimeScaleController) nothing is read or latched.
    /// All rules live in plain C# on planar Vector2 (x = world X, y = world Z): <see cref="PlayerMovementModel"/>,
    /// <see cref="DashController"/>, <see cref="AimController"/>. Vector3 appears only here, converted through
    /// <see cref="GroundPlane"/> or by building the velocity.
    ///
    /// Mover (M1 decision, TECHNICAL_DECISIONS P38): a NON-kinematic Rigidbody driven by velocity, gravity off,
    /// Y position and all rotation frozen, ContinuousDynamic collision detection, interpolation on. Walls and obstacles
    /// are static, so the engine's own contact resolution stops the dash at walls without hand-written sweeps.
    /// The body settings are enforced in Awake so the adapter is correct however it was created.
    /// The actor's pivot is at its feet on Y = 0; presentation height lives on the Visual child, never on this body.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlayerBody3D : MonoBehaviour
    {
        private Rigidbody _body;
        private IPlayerInput _input;
        private PlayerRuntimeState _state;
        private DashController _dash;
        private AimController _aim;
        private Camera _worldCamera;
        private Vector2 _move;
        private bool _dashRequested;

        [SerializeField, Tooltip("Optional manual-aim override (pointer or right stick). Off by default: Brotato-style move-only control, aim is automatic (P47).")]
        private bool allowManualAim;

        /// <summary>When false (default) pointer and stick aim are ignored and facing follows movement until the auto-target system sets it.</summary>
        public bool AllowManualAim { get => allowManualAim; set => allowManualAim = value; }

        public PlayerRuntimeState State => _state;

        /// <summary>Planar position (x = world X, y = world Z) of the physics body.</summary>
        public Vector2 PlanarPosition => GroundPlane.ToPlanar(_body != null ? _body.position : transform.position);

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            ApplyPlanarBodySettings(_body);
        }

        /// <summary>Gravity off, planar-constrained, continuous collision: the approved planar actor setup (P22).</summary>
        public static void ApplyPlanarBodySettings(Rigidbody body)
        {
            body.isKinematic = false;
            body.useGravity = false;
            body.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        /// <param name="worldCamera">Game camera used to convert the pointer to the ground plane. May be null (no pointer world point).</param>
        public void Initialize(IPlayerInput input, PlayerRuntimeState state, Camera worldCamera)
        {
            _input = input;
            _state = state;
            _worldCamera = worldCamera;
            _dash = new DashController(state);
            _aim = new AimController(state);
            if (TryGetComponent(out PlayerAnimationBridge bridge)) bridge.Initialize(state);
            if (TryGetComponent(out PlayerVisualAdapter visual)) visual.Initialize(state);
        }

        private void Update()
        {
            if (_input == null || _state == null) return;
            if (Time.timeScale <= 0f)
            {
                _dashRequested = false;
                return;
            }

            _move = _input.Move;
            if (_input.DashPressedThisFrame) _dashRequested = true;

            if (!allowManualAim)
            {
                _state.IsManualAim = false;
                if (_move.sqrMagnitude > 1e-4f) _state.Facing = _move.normalized;
                return;
            }

            Vector2 stick = _input.AimDirection;
            _aim.Tick(Time.deltaTime, _input.AimScreenPosition, stick);
            _state.IsManualAim = _aim.IsManual;

            if (_aim.IsManual) UpdateManualAim(stick);
            else if (_move.sqrMagnitude > 1e-4f) _state.Facing = _move.normalized;
        }

        private void UpdateManualAim(Vector2 stick)
        {
            Vector2 originPlanar = PlanarPosition;
            if (_aim.Source == AimSource.Stick)
            {
                _state.ManualAimDirection = stick.normalized;
                _state.ManualAimWorldPoint = originPlanar + _state.ManualAimDirection;
            }
            else if (_worldCamera != null)
            {
                // Pointer -> camera ray -> intersection with Y = 0 (pure math, no physics query).
                Vector2 screen = _input.AimScreenPosition;
                Ray ray = _worldCamera.ScreenPointToRay(new Vector3(screen.x, screen.y, 0f));
                if (GroundPlane.TryIntersectRay(ray, out Vector2 pointPlanar))
                {
                    _state.ManualAimWorldPoint = pointPlanar;
                    Vector2 toPoint = pointPlanar - originPlanar;
                    if (toPoint.sqrMagnitude > 1e-6f) _state.ManualAimDirection = toPoint.normalized;
                }
            }
            if (_state.ManualAimDirection.sqrMagnitude > 1e-6f) _state.Facing = _state.ManualAimDirection;
        }

        private void FixedUpdate()
        {
            if (_input == null || _state == null) return;
            float dt = Time.fixedDeltaTime;

            if (_dashRequested)
            {
                _dashRequested = false; // not buffered: a press during cooldown is dropped
                if (_dash.TryStart(_move, _state.Facing)) _state.Velocity = Vector2.zero;
            }

            bool dashingThisStep = _dash.IsDashing;
            Vector2 dashVelocity = _dash.Tick(dt);

            Vector2 appliedPlanar;
            if (dashingThisStep)
            {
                appliedPlanar = dashVelocity;
            }
            else
            {
                _state.Velocity = PlayerMovementModel.Step(_state.Velocity, _move, _state.MoveSpeed, _state.AccelTime, _state.DecelTime, dt);
                appliedPlanar = _state.Velocity;
            }

            _state.Speed = appliedPlanar.magnitude;
            // Planar (x, y) -> world (x, 0, y). Y velocity is always zero: the actor stays on the ground plane.
            _body.linearVelocity = GroundPlane.ToWorld(appliedPlanar);
        }
    }
}
