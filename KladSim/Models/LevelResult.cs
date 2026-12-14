namespace KladSim.Models
{
    public class LevelResult
    {
        public LevelResult(bool isWin, int completedLevel, int moneyEarned, PlayerProgress progress)
        {
            IsWin = isWin;
            CompletedLevel = completedLevel;
            MoneyEarned = moneyEarned;
            Progress = progress;
        }

        public bool IsWin { get; }
        public int CompletedLevel { get; }
        public int MoneyEarned { get; }
        public PlayerProgress Progress { get; }
        public bool IsLoss => !IsWin;
    }
}
