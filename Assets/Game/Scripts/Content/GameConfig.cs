using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MutationSurvivor.Content
{
    /// <summary>
    /// FOUNDATION EXAMPLE of configuration: application-wide settings and required references.
    /// Camera/arena sizes are PROPOSED (landscape 16:9 reference on the XZ plane, orientation is Pending approval).
    /// </summary>
    [CreateAssetMenu(menuName = "Mutation Survivor/Foundation/Game Config")]
    public sealed class GameConfig : DefinitionBase
    {
        [Header("Required references")]
        [SerializeField] private InputActionAsset controls;

        [Header("Camera reference view (world units) - Proposed")]
        [Tooltip("The area that must always be fully visible. Extra aspect ratios reveal extra border, never crop this.")]
        [SerializeField] private float referenceWorldWidth = 20f;
        [SerializeField] private float referenceWorldHeight = 11.25f;

        [Tooltip("Explicit orthographic size (half of the visible Z extent, metres). 0 = fit the reference area. UNRESOLVED: the final value is calibrated in the M2 prototype.")]
        [SerializeField] private float orthographicSizeOverride = 0f;

        [Header("Foundation test arena (world units) - Proposed")]
        [SerializeField] private float arenaWidth = 18f;
        [SerializeField] private float arenaHeight = 10f;

        public InputActionAsset Controls => controls;
        public float ReferenceWorldWidth => referenceWorldWidth;
        public float ReferenceWorldHeight => referenceWorldHeight;
        public float OrthographicSizeOverride => orthographicSizeOverride;
        public float ArenaWidth => arenaWidth;
        public float ArenaHeight => arenaHeight;

        public override void Validate(List<string> errors)
        {
            base.Validate(errors);
            if (controls == null) errors.Add($"{name}: Controls (InputActionAsset) is missing.");
            if (referenceWorldWidth <= 0f || referenceWorldHeight <= 0f) errors.Add($"{name}: reference view size must be > 0.");
            if (orthographicSizeOverride < 0f) errors.Add($"{name}: orthographicSizeOverride must be >= 0 (0 = fit the reference area).");
            if (arenaWidth <= 0f || arenaHeight <= 0f) errors.Add($"{name}: arena size must be > 0.");
            if (arenaWidth > referenceWorldWidth || arenaHeight > referenceWorldHeight)
                errors.Add($"{name}: arena must fit inside the reference view for a fixed camera.");
        }
    }
}
