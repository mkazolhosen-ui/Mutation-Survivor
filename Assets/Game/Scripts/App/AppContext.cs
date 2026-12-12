using System;
using MutationSurvivor.Content;
using MutationSurvivor.Inputs;
using UnityEngine;

namespace MutationSurvivor.App
{
    /// <summary>
    /// Application-lifetime services, created once by <see cref="Bootstrapper"/>.
    /// <see cref="Current"/> exists only for scene composition roots (e.g. ArenaController, MainMenuController),
    /// which read it once and pass the pieces they need to their components explicitly.
    /// Gameplay components must not read <see cref="Current"/> themselves.
    /// </summary>
    public sealed class AppContext : IDisposable
    {
        private readonly InputActionsPlayerInput _input;
        private readonly IPlayerInput _controls;
        private readonly TimeScaleController _timeScale;

        public static AppContext Current { get; private set; }

        public GameConfig Config { get; }
        public GameStateMachine State { get; }
        public SceneLoader Scenes { get; }
        /// <summary>Keyboard (and optional mouse aim) merged with the mouse/touch drag stick (Brotato-style, P47).</summary>
        public IPlayerInput Controls => _controls;

        public AppContext(GameConfig config)
        {
            Config = config ?? throw new ArgumentNullException(nameof(config));
            State = new GameStateMachine(GameState.MainMenu);
            Scenes = new SceneLoader();
            _input = new InputActionsPlayerInput(config.Controls);
            _controls = new CompositePlayerInput(_input, new PointerStickInput());
            _timeScale = new TimeScaleController(State);
            _input.Enable();
        }

        internal static void SetCurrent(AppContext context) => Current = context;

        internal static void ClearCurrent(AppContext context)
        {
            if (Current == context) Current = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Current = null; // supports Enter Play Mode without domain reload

        public void Dispose()
        {
            _timeScale.Dispose();
            _input.Dispose();
        }
    }
}
