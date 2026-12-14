using System;
using System.Windows;
using KladSim.Data;
using KladSim.Services;

namespace KladSim
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                var saveRepository = new SqliteGameSaveRepository();
                var navigationService = new WpfNavigationService(saveRepository, new WpfDialogService());
                navigationService.ShowNameInput();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"Не удалось запустить приложение: {exception.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}
