namespace MutationSurvivor.App
{
    /// <summary>Top-level application/run states. Victory is included per UNITY_BLUEPRINT (run lifecycle).</summary>
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        UpgradeSelection,
        GameOver,
        Victory
    }

    public readonly struct GameStateChange
    {
        public readonly GameState From;
        public readonly GameState To;

        public GameStateChange(GameState from, GameState to)
        {
            From = from;
            To = to;
        }
    }
}
