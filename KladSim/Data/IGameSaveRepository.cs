using KladSim.Models;

namespace KladSim.Data
{
    public interface IGameSaveRepository
    {
        PlayerProgress? LoadGame(string playerName);
        void SaveGame(PlayerProgress progress);
    }
}
