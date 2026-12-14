using System;
using System.Windows.Input;
using KladSim.Data;
using KladSim.Models;
using KladSim.Services;

namespace KladSim.ViewModels
{
    public class NameInputViewModel : ObservableObject
    {
        private readonly IGameSaveRepository _saveRepository;
        private readonly INavigationService _navigationService;
        private string _playerName = "";
        private string _errorMessage = "";

        public NameInputViewModel(IGameSaveRepository saveRepository, INavigationService navigationService)
        {
            _saveRepository = saveRepository;
            _navigationService = navigationService;
            StartCommand = new RelayCommand(StartGame);
        }

        public string PlayerName
        {
            get => _playerName;
            set
            {
                if (SetProperty(ref _playerName, value)) ErrorMessage = "";
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            private set => SetProperty(ref _errorMessage, value);
        }

        public ICommand StartCommand { get; }

        private void StartGame()
        {
            string playerName = PlayerName.Trim();
            if (playerName.Length == 0)
            {
                ErrorMessage = "Пожалуйста, введите имя!";
                return;
            }

            try
            {
                PlayerProgress progress = _saveRepository.LoadGame(playerName)
                    ?? new PlayerProgress(playerName);
                _navigationService.ShowGame(progress);
            }
            catch (Exception exception)
            {
                ErrorMessage = $"Не удалось загрузить сохранение: {exception.Message}";
            }
        }
    }
}
