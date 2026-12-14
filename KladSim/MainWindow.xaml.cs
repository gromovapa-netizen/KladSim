using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using KladSim.Data;
using KladSim.Views;

namespace KladSim
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _gameLoop;
        private DispatcherTimer _secondTimer;

        private double _playerX = 400;
        private double _playerY = 300;
        private double _baseSpeed = 5;
        private double _currentSpeed = 5;
        private bool _isUp, _isDown, _isLeft, _isRight;

        // Используем стандартные Rectangle
        private List<Rectangle> _crates = new List<Rectangle>();
        private Rectangle _carriedCrate = null;
        private Random _rng = new Random();
        private int _spawnTimer = 0;

        private string _playerName;
        private int _money = 0;
        private int _level = 1;
        private int _lives = 3;
        private int _timeLeft = 60;
        private int _cratesLeft = 10;

        private DbManager _db = new DbManager();
        private bool _isGameOver = false;

        private Color[] _boxColors = new Color[]
        {
            Color.FromRgb(255, 82, 82),   // 0 - Red
            Color.FromRgb(68, 138, 255),  // 1 - Blue
            Color.FromRgb(105, 240, 174), // 2 - Green
            Color.FromRgb(224, 64, 251)   // 3 - Purple
        };

        public MainWindow(string playerName)
        {
            InitializeComponent();
            _playerName = playerName;
            TxtPlayerName.Text = $"Имя: {_playerName}";

            var save = _db.LoadGame();
            _money = save.money;
            _level = save.level;

            if (_level >= 2)
            {
                _timeLeft = 60;
                _cratesLeft = 10;
                TxtHint.Text = "Уровень 2: Берегите хрупкие (желтая рамка)! Тяжелые (серая рамка) замедляют.";
            }

            TxtMoney.Text = $"Монеты: {_money}";
            TxtLevel.Text = $"Уровень: {_level}";
            TxtGoal.Text = $"Осталось: {_cratesLeft}";

            DrawPallets();

            Canvas.SetLeft(PlayerSprite, _playerX);
            Canvas.SetTop(PlayerSprite, _playerY);

            _gameLoop = new DispatcherTimer();
            _gameLoop.Interval = TimeSpan.FromMilliseconds(16);
            _gameLoop.Tick += GameLoop_Tick;
            _gameLoop.Start();

            _secondTimer = new DispatcherTimer();
            _secondTimer.Interval = TimeSpan.FromSeconds(1);
            _secondTimer.Tick += SecondTimer_Tick;
            _secondTimer.Start();
        }

        private void DrawPallets()
        {
            var pallets = new[]
            {
                (PalletRed, _boxColors[0]),
                (PalletBlue, _boxColors[1]),
                (PalletGreen, _boxColors[2]),
                (PalletPurple, _boxColors[3])
            };

            foreach (var (canvas, color) in pallets)
            {
                canvas.Children.Add(new Rectangle { Width = 80, Height = 80, Fill = new SolidColorBrush(color), Opacity = 0.3 });

                for (int i = 0; i < 5; i++)
                {
                    var board = new Rectangle
                    {
                        Width = 12,
                        Height = 76,
                        Fill = new SolidColorBrush(Color.FromRgb(160, 110, 60))
                    };
                    Canvas.SetLeft(board, 4 + i * 15);
                    Canvas.SetTop(board, 2);
                    canvas.Children.Add(board);
                }
            }
        }

        private void SecondTimer_Tick(object? sender, EventArgs e)
        {
            if (_isGameOver) return;
            _timeLeft--;
            TxtTimer.Text = $"Время: {_timeLeft}";
            if (_timeLeft <= 0) EndLevel(false);
        }

        private void GameLoop_Tick(object? sender, EventArgs e)
        {
            if (_isGameOver) return;

            if (_isUp) _playerY -= _currentSpeed;
            if (_isDown) _playerY += _currentSpeed;
            if (_isLeft) _playerX -= _currentSpeed;
            if (_isRight) _playerX += _currentSpeed;

            if (_playerX < 0) _playerX = 0;
            if (_playerX > 740) _playerX = 740;
            if (_playerY < 0) _playerY = 0;
            if (_playerY > 540) _playerY = 540;

            Canvas.SetLeft(PlayerSprite, _playerX);
            Canvas.SetTop(PlayerSprite, _playerY);

            if (_carriedCrate != null)
            {
                Canvas.SetLeft(_carriedCrate, _playerX);
                Canvas.SetTop(_carriedCrate, _playerY - 30);
            }

            _spawnTimer++;
            if (_spawnTimer > 120)
            {
                SpawnCrate();
                _spawnTimer = 0;
            }

            for (int i = _crates.Count - 1; i >= 0; i--)
            {
                var crate = _crates[i];
                double currentX = Canvas.GetLeft(crate);
                currentX += 1;

                if (currentX > 700)
                {
                    GameCanvas.Children.Remove(crate);
                    _crates.RemoveAt(i);
                }
                else
                {
                    Canvas.SetLeft(crate, currentX);
                }
            }
        }

        private void SpawnCrate()
        {
            if (_cratesLeft <= 0) return;

            int colorIndex = _rng.Next(0, 4);
            Color boxColor = _boxColors[colorIndex];

            string boxType = "Normal";
            if (_level >= 2)
            {
                int typeRandom = _rng.Next(0, 10);
                if (typeRandom < 2) boxType = "Heavy";
                else if (typeRandom < 5) boxType = "Fragile";
            }

            var crate = new Rectangle
            {
                Width = 40,
                Height = 40,
                Fill = new SolidColorBrush(boxColor),
                Stroke = Brushes.White,
                StrokeThickness = 2,
                RadiusX = 5,
                RadiusY = 5,
                // Сохраняем цвет и тип в Tag через разделитель
                Tag = $"{colorIndex}|{boxType}"
            };

            if (boxType == "Heavy")
            {
                crate.Stroke = Brushes.Gray;
                crate.StrokeThickness = 4;
            }
            else if (boxType == "Fragile")
            {
                crate.Stroke = Brushes.Yellow;
                crate.StrokeThickness = 3;
            }

            Canvas.SetLeft(crate, 100);
            Canvas.SetTop(crate, 410);
            GameCanvas.Children.Add(crate);
            _crates.Add(crate);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (_isGameOver) return;

            if (e.Key == Key.W || e.Key == Key.Up) _isUp = true;
            if (e.Key == Key.S || e.Key == Key.Down) _isDown = true;
            if (e.Key == Key.A || e.Key == Key.Left) _isLeft = true;
            if (e.Key == Key.D || e.Key == Key.Right) _isRight = true;

            if (e.Key == Key.Space)
            {
                if (_carriedCrate == null) TryPickupCrate();
                else DropCrate();
            }
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.W || e.Key == Key.Up) _isUp = false;
            if (e.Key == Key.S || e.Key == Key.Down) _isDown = false;
            if (e.Key == Key.A || e.Key == Key.Left) _isLeft = false;
            if (e.Key == Key.D || e.Key == Key.Right) _isRight = false;
        }

        private void TryPickupCrate()
        {
            foreach (var crate in _crates)
            {
                double cx = Canvas.GetLeft(crate);
                double cy = Canvas.GetTop(crate);

                if (Math.Abs(_playerX - cx) < 50 && Math.Abs(_playerY - cy) < 50)
                {
                    _carriedCrate = crate;
                    _crates.Remove(crate);

                    string[] tagParts = _carriedCrate.Tag.ToString().Split('|');
                    string type = tagParts[1];

                    if (type == "Heavy")
                    {
                        _currentSpeed = _baseSpeed / 2;
                        TxtHint.Text = "Тяжелая коробка! Вы идете медленнее.";
                    }
                    else
                    {
                        _currentSpeed = _baseSpeed;
                        TxtHint.Text = type == "Fragile" ? "Хрупкая коробка! Не бросайте её!" : "";
                    }
                    return;
                }
            }
        }

        private void DropCrate()
        {
            string[] tagParts = _carriedCrate.Tag.ToString().Split('|');
            int crateColorIndex = int.Parse(tagParts[0]);
            string crateType = tagParts[1];

            bool isCorrect = false;
            bool inPalletZone = false;

            if (_playerX >= 100 && _playerX <= 180 && _playerY >= 50 && _playerY <= 130)
            {
                inPalletZone = true;
                if (crateColorIndex == 0) isCorrect = true;
            }
            else if (_playerX >= 250 && _playerX <= 330 && _playerY >= 50 && _playerY <= 130)
            {
                inPalletZone = true;
                if (crateColorIndex == 1) isCorrect = true;
            }
            else if (_playerX >= 400 && _playerX <= 480 && _playerY >= 50 && _playerY <= 130)
            {
                inPalletZone = true;
                if (crateColorIndex == 2) isCorrect = true;
            }
            else if (_playerX >= 550 && _playerX <= 630 && _playerY >= 50 && _playerY <= 130)
            {
                inPalletZone = true;
                if (crateColorIndex == 3) isCorrect = true;
            }

            if (!inPalletZone && crateType == "Fragile")
            {
                _lives--;
                TxtLives.Text = $"Жизни: {new string('❤', _lives)}";
                MessageBox.Show("Вы бросили хрупкую коробку! Она разбилась. -1 жизнь.", "Осторожно!");
                GameCanvas.Children.Remove(_carriedCrate);
                _carriedCrate = null;
                _currentSpeed = _baseSpeed;

                if (_lives <= 0) EndLevel(false);
                return;
            }

            if (isCorrect)
            {
                GameCanvas.Children.Remove(_carriedCrate);
                _carriedCrate = null;
                _cratesLeft--;
                _money += 50;
                TxtGoal.Text = $"Осталось: {_cratesLeft}";
                TxtMoney.Text = $"Монеты: {_money}";
                _currentSpeed = _baseSpeed;

                if (_cratesLeft <= 0) EndLevel(true);
            }
            else if (inPalletZone)
            {
                _lives--;
                TxtLives.Text = $"Жизни: {new string('❤', _lives)}";
                GameCanvas.Children.Remove(_carriedCrate);
                _carriedCrate = null;
                _currentSpeed = _baseSpeed;

                if (_lives <= 0) EndLevel(false);
            }
            else
            {
                Canvas.SetLeft(_carriedCrate, _playerX);
                Canvas.SetTop(_carriedCrate, _playerY);
                _crates.Add(_carriedCrate);
                _carriedCrate = null;
                _currentSpeed = _baseSpeed;
            }
        }

        private void EndLevel(bool isWin)
        {
            _isGameOver = true;
            _gameLoop.Stop();
            _secondTimer.Stop();

            if (isWin)
            {
                _level++;
                _db.SaveGame(_playerName, _money, _level);
            }
            else
            {
                _db.SaveGame(_playerName, _money, _level);
            }

            ResultWindow resultWin = new ResultWindow(isWin, _money, _level);
            resultWin.Show();
            this.Close();
        }

        private void GoToCanteen_Click(object sender, RoutedEventArgs e) { TxtHint.Text = "Вы в столовой..."; }
        private void GoToSmoking_Click(object sender, RoutedEventArgs e) { TxtHint.Text = "Вы в курилке..."; }
    }
}