using UnityEngine;

namespace MutationSurvivor.Presentation
{
    /// <summary>
    /// Fixed orthographic, directly-overhead world camera (P19). Pose: position (0, 20, 0), rotation (90, 0, 0):
    /// looking straight down, screen right = +X, screen up = +Z. It never follows, tilts, yaws or rotates after setup;
    /// it only adapts its orthographic size when the screen size or aspect changes. World rendering only: UI is
    /// rendered separately (IMGUI now; Screen Space Overlay canvas later).
    /// Orthographic Size is configurable: either fitted to a reference area (<see cref="CameraFit"/>) or an explicit
    /// override. The final size is UNRESOLVED and is calibrated in the M2 prototype.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class FixedTopDownCamera : MonoBehaviour
    {
        /// <summary>Camera height above the ground plane, metres (P19, approved).</summary>
        public const float Height = 20f;

        /// <summary>Proposed placeholder clip planes (P19): must enclose the ground and the tallest object.</summary>
        public const float NearClip = 0.3f;
        public const float FarClip = 60f;

        /// <summary>Camera position of the approved overhead pose.</summary>
        public static readonly Vector3 PoseOrigin = new Vector3(0f, Height, 0f);

        /// <summary>Camera rotation of the approved overhead pose.</summary>
        public static Quaternion PoseRotation => Quaternion.Euler(90f, 0f, 0f);

        private Camera _camera;
        private float _referenceWidth = 20f;
        private float _referenceHeight = 11.25f;
        private float _sizeOverride;
        private int _lastWidth;
        private int _lastHeight;
        private bool _configured;

        /// <summary>Puts a transform into the approved overhead pose. Also used by editor setup so the Scene view matches Play Mode.</summary>
        public static void ApplyPose(Transform target) => target.SetPositionAndRotation(PoseOrigin, PoseRotation);

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _camera.orthographic = true;
            _camera.nearClipPlane = NearClip;
            _camera.farClipPlane = FarClip;
            ApplyPose(transform);
        }

        /// <param name="referenceWidth">Reference area width on X, metres. Always fully visible when no override is set.</param>
        /// <param name="referenceHeight">Reference area depth on Z, metres.</param>
        /// <param name="orthographicSizeOverride">Explicit orthographic size (half of visible Z extent). 0 or less means fit the reference area.</param>
        public void Configure(float referenceWidth, float referenceHeight, float orthographicSizeOverride = 0f)
        {
            _referenceWidth = referenceWidth;
            _referenceHeight = referenceHeight;
            _sizeOverride = orthographicSizeOverride;
            _configured = true;
            Apply();
        }

        private void LateUpdate()
        {
            // Defensive: the pose is fixed; nothing may move or rotate this camera.
            if (transform.position != PoseOrigin || transform.rotation != PoseRotation) ApplyPose(transform);
            if (_configured && (Screen.width != _lastWidth || Screen.height != _lastHeight)) Apply();
        }

        private void Apply()
        {
            _lastWidth = Screen.width;
            _lastHeight = Screen.height;
            if (_lastHeight <= 0) return;
            float aspect = (float)_lastWidth / _lastHeight;
            _camera.orthographicSize = ComputeSize(_referenceWidth, _referenceHeight, _sizeOverride, aspect);
        }

        /// <summary>Orthographic size: the explicit override when positive, otherwise the size that fits the reference area.</summary>
        public static float ComputeSize(float referenceWidth, float referenceHeight, float orthographicSizeOverride, float screenAspect)
            => orthographicSizeOverride > 0f
                ? orthographicSizeOverride
                : CameraFit.OrthographicSize(referenceWidth, referenceHeight, screenAspect);
    }
}
