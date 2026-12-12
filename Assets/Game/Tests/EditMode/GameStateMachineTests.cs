using System;
using System.Collections.Generic;
using MutationSurvivor.App;
using NUnit.Framework;

namespace MutationSurvivor.Tests
{
    public class GameStateMachineTests
    {
        [Test]
        public void StartsInMainMenu()
        {
            Assert.AreEqual(GameState.MainMenu, new GameStateMachine().Current);
        }

        [Test]
        public void MainMenuToPlayingToPausedAndBack()
        {
            var sm = new GameStateMachine();
            Assert.IsTrue(sm.TryTransitionTo(GameState.Playing));
            Assert.IsTrue(sm.TryTransitionTo(GameState.Paused));
            Assert.IsTrue(sm.TryTransitionTo(GameState.Playing));
            Assert.AreEqual(GameState.Playing, sm.Current);
        }

        [Test]
        public void IllegalTransitionIsRejectedAndStateUnchanged()
        {
            var sm = new GameStateMachine();
            Assert.IsFalse(sm.TryTransitionTo(GameState.Paused));
            Assert.AreEqual(GameState.MainMenu, sm.Current);
            Assert.Throws<InvalidOperationException>(() => sm.TransitionTo(GameState.GameOver));
        }

        [Test]
        public void SelfTransitionIsRejected()
        {
            var sm = new GameStateMachine(GameState.Playing);
            Assert.IsFalse(sm.TryTransitionTo(GameState.Playing));
        }

        [Test]
        public void UpgradeSelectionOnlyReturnsToPlaying()
        {
            var sm = new GameStateMachine(GameState.UpgradeSelection);
            Assert.IsFalse(sm.CanTransitionTo(GameState.Paused));
            Assert.IsFalse(sm.CanTransitionTo(GameState.MainMenu));
            Assert.IsTrue(sm.CanTransitionTo(GameState.Playing));
        }

        [Test]
        public void GameOverAndVictoryCanRestartOrExit()
        {
            foreach (var end in new[] { GameState.GameOver, GameState.Victory })
            {
                var sm = new GameStateMachine(end);
                Assert.IsTrue(sm.CanTransitionTo(GameState.Playing), end.ToString());
                Assert.IsTrue(sm.CanTransitionTo(GameState.MainMenu), end.ToString());
            }
        }

        [Test]
        public void ChangedEventReportsFromAndTo()
        {
            var sm = new GameStateMachine();
            var received = new List<GameStateChange>();
            sm.Changed.Subscribe(received.Add);
            sm.TransitionTo(GameState.Playing);
            Assert.AreEqual(1, received.Count);
            Assert.AreEqual(GameState.MainMenu, received[0].From);
            Assert.AreEqual(GameState.Playing, received[0].To);
        }

        [Test]
        public void RejectedTransitionDoesNotRaiseEvent()
        {
            var sm = new GameStateMachine();
            int count = 0;
            sm.Changed.Subscribe(_ => count++);
            sm.TryTransitionTo(GameState.Paused);
            Assert.AreEqual(0, count);
        }

        [Test]
        public void FrozenStatesMatchPauseSemantics()
        {
            Assert.IsFalse(TimeScaleController.IsGameplayFrozen(GameState.MainMenu));
            Assert.IsFalse(TimeScaleController.IsGameplayFrozen(GameState.Playing));
            Assert.IsTrue(TimeScaleController.IsGameplayFrozen(GameState.Paused));
            Assert.IsTrue(TimeScaleController.IsGameplayFrozen(GameState.UpgradeSelection));
            Assert.IsTrue(TimeScaleController.IsGameplayFrozen(GameState.GameOver));
            Assert.IsTrue(TimeScaleController.IsGameplayFrozen(GameState.Victory));
        }
    }
}
