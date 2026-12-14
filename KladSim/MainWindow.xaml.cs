using System;
using System.Windows;
using System.Windows.Input;
using KladSim.ViewModels;

namespace KladSim
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (DataContext is GameViewModel viewModel) viewModel.HandleKeyDown(e.Key);
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            if (DataContext is GameViewModel viewModel) viewModel.HandleKeyUp(e.Key);
        }

        private void Window_Closed(object? sender, EventArgs e)
        {
            if (DataContext is GameViewModel viewModel) viewModel.Dispose();
        }
    }
}
