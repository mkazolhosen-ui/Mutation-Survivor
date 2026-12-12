using MutationSurvivor.Content;
using MutationSurvivor.Gameplay.Player;
using MutationSurvivor.Physics3D;
using MutationSurvivor.Presentation;
using MutationSurvivor.UI;
using UnityEngine;

namespace MutationSurvivor.App
{
    /// <summary>
    /// Composition root for the Arena scene: reads <see cref="AppContext"/> once and wires explicit dependencies
    /// into scene components. Also translates the Pause input into a state request.
    /// It contains no movement or gameplay rules.
    /// </summary>
    public sealed class ArenaController : MonoBehaviour
    {
        [SerializeField] private FixedTopDownCamera fixedCamera;
        [SerializeField] private PlayerBody3D player;
        [SerializeField] private PlayerDefinition playerDefinition;
        [SerializeField] private FoundationHud hud;

        private AppContext _context;

        private void Start()
        {
            _context = AppContext.Current;
            if (_context == null)
            {
                Debug.LogError("No AppContext. Press Play from the Bootstrap scene (build index 0).");
                enabled = false;
                return;
            }

            if (fixedCamera == null || player == null || playerDefinition == null || hud == null)
            {
                Debug.LogError("ArenaController: scene references are missing (" +
                    (fixedCamera == null ? "fixedCamera " : "") +
                    (player == null ? "player " : "") +
                    (playerDefinition == null ? "playerDefinition " : "") +
                    (hud == null ? "hud " : "") +
                    "). Re-run 'Mutation Survivor > Setup > Run Foundation Setup'.");
                enabled = false;
                return;
            }

            var config = _context.Config;
            fixedCamera.Configure(config.ReferenceWorldWidth, config.ReferenceWorldHeight, config.OrthographicSizeOverride);
            player.Initialize(_context.Controls, new PlayerRuntimeState(playerDefinition), fixedCamera.GetComponent<Camera>());
            hud.Initialize(_context);

            // Arena opened by a normal flow is already Playing; this covers a fresh start.
            _context.State.TryTransitionTo(GameState.Playing);
        }

        private void Update()
        {
            if (_context == null || !_context.Controls.PausePressedThisFrame) return;

            var state = _context.State;
            if (state.Current == GameState.Playing) state.TryTransitionTo(GameState.Paused);
            else if (state.Current == GameState.Paused) state.TryTransitionTo(GameState.Playing);
        }
    }
}
