using System.Windows;

namespace KladSim.Services
{
    public class WpfDialogService : IDialogService
    {
        public void ShowWarning(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
