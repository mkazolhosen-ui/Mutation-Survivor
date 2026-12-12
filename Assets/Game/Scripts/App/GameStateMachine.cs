using System;
using System.Collections.Generic;

namespace MutationSurvivor.App
{
    /// <summary>
    /// Pure C# state machine for the application/run state. Owns the legal-transition table.
    /// It performs no scene loading and no time-scale changes; other systems react to <see cref="Changed"/>.
    /// </summary>
    public sealed class GameStateMachine
    {
        // Proposed transition table (design details such as upgrade-selection exits are Pending).
        private static readonly Dictionary<GameState, GameState[]> Allowed = new Dictionary<GameState, GameState[]>
        {
            { GameState.MainMenu, new[] { GameState.Playing } },
            { GameState.Playing, new[] { GameState.Paused, GameState.UpgradeSelection, GameState.GameOver, GameState.Victory, GameState.MainMenu } },
            { GameState.Paused, new[] { GameState.Playing, GameState.MainMenu } },
            { GameState.UpgradeSelection, new[] { GameState.Playing } },
            { GameState.GameOver, new[] { GameState.Playing, GameState.MainMenu } },
            { GameState.Victory, new[] { GameState.Playing, GameState.MainMenu } },
        };

        public GameState Current { get; private set; }

        public EventChannel<GameStateChange> Changed { get; } = new EventChannel<GameStateChange>();

        public GameStateMachine(GameState initial = GameState.MainMenu)
        {
            Current = initial;
        }

        public bool CanTransitionTo(GameState next)
        {
            return Array.IndexOf(Allowed[Current], next) >= 0;
        }

        public bool TryTransitionTo(GameState next)
        {
            if (!CanTransitionTo(next)) return false;
            var from = Current;
            Current = next;
            Changed.Raise(new GameStateChange(from, next));
            return true;
        }

        public void TransitionTo(GameState next)
        {
            if (!TryTransitionTo(next))
            {
                throw new InvalidOperationException($"Illegal game state transition {Current} -> {next}.");
            }
        }
    }
}
