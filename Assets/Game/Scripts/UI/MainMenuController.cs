using MutationSurvivor.App;
using UnityEngine;

namespace MutationSurvivor.UI
{
    /// <summary>
    /// Placeholder main menu (IMGUI) that exercises the state machine and scene flow.
    /// Replace with Unity UI in the Presentation workstream. Composition root for the Menu scene.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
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

            // Returning from a run: make sure we are in MainMenu state.
            _context.State.TryTransitionTo(GameState.MainMenu);
        }

        private void OnGUI()
        {
            if (_context == null) return;
            GuiScale.Begin();
            float w = GuiScale.Width;
            float h = GuiScale.Height;

            GUI.Label(new Rect(w / 2f - 150f, h / 2f - 90f, 300f, 30f), "MUTATION SURVIVOR 2.0 (foundation)");
            if (GUI.Button(new Rect(w / 2f - 100f, h / 2f - 40f, 200f, 50f), "Start (test arena)"))
            {
                if (_context.State.TryTransitionTo(GameState.Playing))
                {
                    _context.Scenes.Load(SceneNames.Arena);
                }
            }
        }
    }
}
