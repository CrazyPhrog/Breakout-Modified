namespace BreakoutStep1
{
    public enum GameState { Ready, Playing, LevelClear, Won, Lost }

    // All score/life/level transitions live here, independent of graphics and input.
    public sealed class GameSession
    {
        public const int TotalLevels = 3;
        public const int StartingLives = 3;
        public GameState State { get; private set; } = GameState.Ready;
        public int Score { get; private set; }
        public int Lives { get; private set; } = StartingLives;
        public int Level { get; private set; } = 1;
        public float BallSpeed => 260 + (Level - 1) * 65;

        public void Launch() { if (State == GameState.Ready) State = GameState.Playing; }
        public void AwardPoint() { if (State == GameState.Playing) Score++; }
        public void BoardCleared()
        {
            if (State == GameState.Playing)
                State = Level == TotalLevels ? GameState.Won : GameState.LevelClear;
        }
        public void LoseBall()
        {
            if (State != GameState.Playing) return;
            Lives--;
            State = Lives == 0 ? GameState.Lost : GameState.Ready;
        }
        public void AdvanceLevel()
        {
            if (State != GameState.LevelClear) return;
            Level++;
            State = GameState.Ready;
        }
        public void Reset()
        {
            Score = 0; Lives = StartingLives; Level = 1; State = GameState.Ready;
        }
    }
}
