using System.Windows.Input;
using KladSim.Models;
using KladSim.Services;

namespace KladSim.ViewModels
{
    public class ResultViewModel
    {
        private readonly LevelResult _result;

        public ResultViewModel(LevelResult result, INavigationService navigationService)
        {
            _result = result;
            NextLevelCommand = new RelayCommand(() => navigationService.ShowGame(result.Progress));
            RetryCommand = new RelayCommand(() => navigationService.ShowGame(result.Progress));
            BackToMenuCommand = new RelayCommand(navigationService.ShowNameInput);
        }

        public bool IsWin => _result.IsWin;
        public bool IsLoss => _result.IsLoss;
        public string Title => IsWin ? "УРОВЕНЬ ПРОЙДЕН!" : "ПРОВАЛ!";
        public string ResultLabel => IsWin ? "Заработано за уровень:" : "Заработано за попытку:";
        public string ScoreText => IsWin ? $"+ {_result.MoneyEarned}" : _result.MoneyEarned.ToString();
        public string TotalMoneyText => $"Всего монет: {_result.Progress.Money}";
        public string LevelInfo => IsWin
            ? $"Вы перешли на {_result.Progress.CurrentLevel} уровень!"
            : $"Вы остались на {_result.Progress.CurrentLevel} уровне.";

        public ICommand NextLevelCommand { get; }
        public ICommand RetryCommand { get; }
        public ICommand BackToMenuCommand { get; }
    }
}
