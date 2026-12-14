using System.Windows;

namespace KladSim.Views
{
    public partial class ResultWindow : Window
    {
        public ResultWindow(bool isWin, int money, int level)
        {
            InitializeComponent();

            if (isWin)
            {
                TxtTitle.Text = "УРОВЕНЬ ПРОЙДЕН!";
                TxtTitle.Foreground = System.Windows.Media.Brushes.LightGreen;
                TxtResult.Text = "Заработано монет:";
                TxtScore.Text = $"+ {money}";
                TxtLevelInfo.Text = $"Вы перешли на {level} уровень!";
            }
            else
            {
                TxtTitle.Text = "ПРОВАЛ!";
                TxtTitle.Foreground = System.Windows.Media.Brushes.IndianRed;
                TxtResult.Text = "Сохранено монет:";
                TxtScore.Text = $"{money}";
                TxtLevelInfo.Text = $"Вы остались на {level} уровне.";
            }
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            // Открываем главное меню заново (или окно ввода имени)
            Views.NameInputWindow menu = new Views.NameInputWindow();
            menu.Show();
            this.Close();
        }
    }
}