using KladSim.Models;

namespace KladSim.Services
{
    public interface INavigationService
    {
        void ShowNameInput();
        void ShowGame(PlayerProgress progress);
        void ShowResult(LevelResult result);
    }
}
