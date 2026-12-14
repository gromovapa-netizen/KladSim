namespace KladSim.Models
{
    public class PlayerProgress
    {
        public PlayerProgress(string playerName, int money = 0, int currentLevel = 1)
        {
            PlayerName = playerName;
            Money = money;
            CurrentLevel = currentLevel;
        }

        public string PlayerName { get; }
        public int Money { get; set; }
        public int CurrentLevel { get; set; }
    }
}
