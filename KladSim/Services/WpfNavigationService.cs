using System.Windows;
using KladSim.Data;
using KladSim.Models;
using KladSim.ViewModels;
using KladSim.Views;

namespace KladSim.Services
{
    public class WpfNavigationService : INavigationService
    {
        private readonly IGameSaveRepository _saveRepository;
        private readonly IDialogService _dialogService;
        private Window? _currentWindow;

        public WpfNavigationService(IGameSaveRepository saveRepository, IDialogService dialogService)
        {
            _saveRepository = saveRepository;
            _dialogService = dialogService;
        }

        public void ShowNameInput()
        {
            var viewModel = new NameInputViewModel(_saveRepository, this);
            ShowWindow(new NameInputWindow { DataContext = viewModel });
        }

        public void ShowGame(PlayerProgress progress)
        {
            var viewModel = new GameViewModel(progress, _saveRepository, _dialogService);
            viewModel.LevelCompleted += OnLevelCompleted;

            ShowWindow(new MainWindow { DataContext = viewModel });

            void OnLevelCompleted(LevelResult result)
            {
                viewModel.LevelCompleted -= OnLevelCompleted;
                ShowResult(result);
            }
        }

        public void ShowResult(LevelResult result)
        {
            var viewModel = new ResultViewModel(result, this);
            ShowWindow(new ResultWindow { DataContext = viewModel });
        }

        private void ShowWindow(Window window)
        {
            Window? previousWindow = _currentWindow;
            _currentWindow = window;
            Application.Current.MainWindow = window;

            window.Show();
            previousWindow?.Close();
        }
    }
}
