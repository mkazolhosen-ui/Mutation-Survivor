using System;
using UnityEngine;

namespace MutationSurvivor.App
{
    /// <summary>
    /// Single authority for freezing gameplay. Pause, level-up choice and end screens set Time.timeScale to 0,
    /// which stops FixedUpdate (physics) and scaled-time logic consistently. UI and input polling use Update
    /// and unscaled time, so they keep working while frozen.
    /// </summary>
    public sealed class TimeScaleController : IDisposable
    {
        private readonly GameStateMachine _state;

        public TimeScaleController(GameStateMachine state)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _state.Changed.Subscribe(OnChanged);
            Apply(_state.Current);
        }

        public static bool IsGameplayFrozen(GameState state)
        {
            return state == GameState.Paused
                || state == GameState.UpgradeSelection
                || state == GameState.GameOver
                || state == GameState.Victory;
        }

        private void OnChanged(GameStateChange change) => Apply(change.To);

        private static void Apply(GameState state)
        {
            Time.timeScale = IsGameplayFrozen(state) ? 0f : 1f;
        }

        public void Dispose()
        {
            _state.Changed.Unsubscribe(OnChanged);
            Time.timeScale = 1f;
        }
    }
}
