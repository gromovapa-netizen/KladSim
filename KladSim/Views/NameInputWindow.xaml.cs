using System.Windows;

namespace KladSim.Views
{
    public partial class NameInputWindow : Window
    {
        public NameInputWindow()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Пожалуйста, введите имя!");
                return;
            }

            MainWindow game = new MainWindow(TxtName.Text);
            game.Show();
            this.Close();
        }
    }
}