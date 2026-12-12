using MutationSurvivor.App;
using UnityEngine;

namespace MutationSurvivor.UI
{
    /// <summary>
    /// Temporary IMGUI overlay for the foundation scene: shows the current state and exposes buttons for
    /// every state transition (also usable by touch). It issues state requests only; it never changes
    /// time scale or loads scenes except the explicit Restart / Main Menu actions. Delete/replace when
    /// real HUD and menus are built.
    /// </summary>
    public sealed class FoundationHud : MonoBehaviour
    {
        private AppContext _context;

        public void Initialize(AppContext context)
        {
            _context = context;
        }

        private void OnGUI()
        {
            if (_context == null) return;
            var state = _context.State;
            GuiScale.Begin();
            float w = GuiScale.Width;
            float h = GuiScale.Height;

            GUI.Label(new Rect(10f, 10f, 400f, 24f), $"State: {state.Current}  (Esc = pause, WASD/arrows = move)");

            Rect center = new Rect(w / 2f - 110f, h / 2f - 60f, 220f, 40f);
            switch (state.Current)
            {
                case GameState.Playing:
                    if (GUI.Button(new Rect(10f, 40f, 120f, 36f), "Pause")) state.TryTransitionTo(GameState.Paused);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    if (GUI.Button(new Rect(10f, 80f, 120f, 30f), "Dbg: Level-up")) state.TryTransitionTo(GameState.UpgradeSelection);
                    if (GUI.Button(new Rect(10f, 114f, 120f, 30f), "Dbg: Game Over")) state.TryTransitionTo(GameState.GameOver);
                    if (GUI.Button(new Rect(10f, 148f, 120f, 30f), "Dbg: Victory")) state.TryTransitionTo(GameState.Victory);
#endif
                    break;
                case GameState.Paused:
                    GUI.Label(new Rect(w / 2f - 40f, center.y - 30f, 120f, 24f), "PAUSED");
                    if (GUI.Button(center, "Resume")) state.TryTransitionTo(GameState.Playing);
                    if (GUI.Button(new Rect(center.x, center.y + 50f, center.width, center.height), "Main Menu")) ExitToMenu();
                    break;
                case GameState.UpgradeSelection:
                    GUI.Label(new Rect(w / 2f - 80f, center.y - 30f, 200f, 24f), "UPGRADE SELECTION (placeholder)");
                    if (GUI.Button(center, "Pick upgrade (debug)")) state.TryTransitionTo(GameState.Playing);
                    break;
                case GameState.GameOver:
                case GameState.Victory:
                    GUI.Label(new Rect(w / 2f - 40f, center.y - 30f, 160f, 24f), state.Current.ToString().ToUpperInvariant());
                    if (GUI.Button(center, "Restart")) Restart();
                    if (GUI.Button(new Rect(center.x, center.y + 50f, center.width, center.height), "Main Menu")) ExitToMenu();
                    break;
            }
        }

        private void Restart()
        {
            if (_context.State.TryTransitionTo(GameState.Playing)) _context.Scenes.Load(SceneNames.Arena);
        }

        private void ExitToMenu()
        {
            if (_context.State.TryTransitionTo(GameState.MainMenu)) _context.Scenes.Load(SceneNames.Menu);
        }
    }
}
