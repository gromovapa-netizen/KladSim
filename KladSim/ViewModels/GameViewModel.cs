using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using KladSim.Data;
using KladSim.Models;
using KladSim.Services;

namespace KladSim.ViewModels
{
    public class GameViewModel : ObservableObject, IDisposable
    {
        private const double BaseSpeed = 5;

        private readonly IGameSaveRepository _saveRepository;
        private readonly IDialogService _dialogService;
        private readonly PlayerProgress _progress;
        private readonly LevelSettings _settings;
        private readonly Random _random = new();
        private readonly DispatcherTimer _gameLoop = new();
        private readonly DispatcherTimer _secondTimer = new();
        private readonly Pallet[] _pallets =
        {
            new(CrateColor.Red, 100, 50, 80, 80),
            new(CrateColor.Blue, 250, 50, 80, 80),
            new(CrateColor.Green, 400, 50, 80, 80),
            new(CrateColor.Purple, 550, 50, 80, 80)
        };

        private double _playerX = 400;
        private double _playerY = 300;
        private double _currentSpeed = BaseSpeed;
        private bool _isUp;
        private bool _isDown;
        private bool _isLeft;
        private bool _isRight;
        private bool _isLevelCompleted;
        private bool _isDisposed;
        private int _spawnTicks;
        private int _money;
        private int _lives;
        private int _timeLeft;
        private int _cratesLeft;
        private int _moneyEarned;
        private string _hint;
        private CrateViewModel? _carriedCrate;

        public GameViewModel(
            PlayerProgress progress,
            IGameSaveRepository saveRepository,
            IDialogService dialogService)
        {
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _saveRepository = saveRepository ?? throw new ArgumentNullException(nameof(saveRepository));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _settings = LevelSettings.ForLevel(progress.CurrentLevel);

            PlayerName = progress.PlayerName;
            Level = progress.CurrentLevel;
            _money = progress.Money;
            _lives = _settings.Lives;
            _timeLeft = _settings.TimeLimit;
            _cratesLeft = _settings.CratesGoal;
            _hint = CreateInitialHint();

            GoToCanteenCommand = new RelayCommand(() => Hint = "Вы в столовой...");
            GoToSmokingCommand = new RelayCommand(() => Hint = "Вы в курилке...");

            _gameLoop.Interval = TimeSpan.FromMilliseconds(16);
            _gameLoop.Tick += GameLoop_Tick;
            _secondTimer.Interval = TimeSpan.FromSeconds(1);
            _secondTimer.Tick += SecondTimer_Tick;

            _gameLoop.Start();
            _secondTimer.Start();
        }

        public event Action<LevelResult>? LevelCompleted;

        public string PlayerName { get; }
        public int Level { get; }
        public ObservableCollection<CrateViewModel> Crates { get; } = new();
        public ICommand GoToCanteenCommand { get; }
        public ICommand GoToSmokingCommand { get; }

        public double PlayerX
        {
            get => _playerX;
            private set => SetProperty(ref _playerX, value);
        }

        public double PlayerY
        {
            get => _playerY;
            private set => SetProperty(ref _playerY, value);
        }

        public int Money
        {
            get => _money;
            private set => SetProperty(ref _money, value);
        }

        public int Lives
        {
            get => _lives;
            private set
            {
                if (SetProperty(ref _lives, value)) OnPropertyChanged(nameof(LivesText));
            }
        }

        public string LivesText => new('❤', Lives);

        public int TimeLeft
        {
            get => _timeLeft;
            private set => SetProperty(ref _timeLeft, value);
        }

        public int CratesLeft
        {
            get => _cratesLeft;
            private set => SetProperty(ref _cratesLeft, value);
        }

        public string Hint
        {
            get => _hint;
            private set => SetProperty(ref _hint, value);
        }

        public void HandleKeyDown(Key key)
        {
            if (_isLevelCompleted || _isDisposed) return;

            switch (key)
            {
                case Key.W:
                case Key.Up:
                    _isUp = true;
                    break;
                case Key.S:
                case Key.Down:
                    _isDown = true;
                    break;
                case Key.A:
                case Key.Left:
                    _isLeft = true;
                    break;
                case Key.D:
                case Key.Right:
                    _isRight = true;
                    break;
                case Key.Space:
                    if (_carriedCrate is null) TryPickupCrate();
                    else DropCrate();
                    break;
                case Key.F1:
                    Hint = "Вы в столовой...";
                    break;
                case Key.F2:
                    Hint = "Вы в курилке...";
                    break;
            }
        }

        public void HandleKeyUp(Key key)
        {
            switch (key)
            {
                case Key.W:
                case Key.Up:
                    _isUp = false;
                    break;
                case Key.S:
                case Key.Down:
                    _isDown = false;
                    break;
                case Key.A:
                case Key.Left:
                    _isLeft = false;
                    break;
                case Key.D:
                case Key.Right:
                    _isRight = false;
                    break;
            }
        }

        public void Dispose()
        {
            if (_isDisposed) return;

            _isDisposed = true;
            _gameLoop.Stop();
            _secondTimer.Stop();
            _gameLoop.Tick -= GameLoop_Tick;
            _secondTimer.Tick -= SecondTimer_Tick;
            LevelCompleted = null;
            Crates.Clear();
            _carriedCrate = null;
        }

        private void GameLoop_Tick(object? sender, EventArgs e)
        {
            if (_isLevelCompleted || _isDisposed) return;

            MovePlayer();
            MoveCarriedCrate();
            UpdateCrateSpawning();
            MoveConveyorCrates();
        }

        private void SecondTimer_Tick(object? sender, EventArgs e)
        {
            if (_isLevelCompleted || _isDisposed) return;

            TimeLeft--;
            if (TimeLeft <= 0) EndLevel(false);
        }

        private void MovePlayer()
        {
            if (_isUp) PlayerY -= _currentSpeed;
            if (_isDown) PlayerY += _currentSpeed;
            if (_isLeft) PlayerX -= _currentSpeed;
            if (_isRight) PlayerX += _currentSpeed;

            PlayerX = Math.Clamp(PlayerX, 0, 740);
            PlayerY = Math.Clamp(PlayerY, 0, 540);
        }

        private void MoveCarriedCrate()
        {
            if (_carriedCrate is null) return;

            _carriedCrate.X = PlayerX;
            _carriedCrate.Y = PlayerY - 30;
        }

        private void UpdateCrateSpawning()
        {
            _spawnTicks++;
            if (_spawnTicks <= 120) return;

            SpawnCrate();
            _spawnTicks = 0;
        }

        private void MoveConveyorCrates()
        {
            for (int i = Crates.Count - 1; i >= 0; i--)
            {
                CrateViewModel crate = Crates[i];
                if (crate.IsCarried || !crate.IsOnConveyor) continue;

                crate.X += 1;
                if (crate.X > 700) Crates.RemoveAt(i);
            }
        }

        private void SpawnCrate()
        {
            if (CratesLeft <= 0) return;

            CrateColor color = (CrateColor)_random.Next(0, 4);
            CrateType type = CrateType.Normal;

            if (_settings.SpecialCratesEnabled)
            {
                int typeRandom = _random.Next(0, 10);
                if (typeRandom < 2) type = CrateType.Heavy;
                else if (typeRandom < 5) type = CrateType.Fragile;
            }

            Crates.Add(new CrateViewModel(new Crate(color, type, 100, 410)));
        }

        private void TryPickupCrate()
        {
            foreach (CrateViewModel crate in Crates)
            {
                if (crate.IsCarried) continue;
                if (Math.Abs(PlayerX - crate.X) >= 50 || Math.Abs(PlayerY - crate.Y) >= 50) continue;

                _carriedCrate = crate;
                crate.IsCarried = true;

                if (crate.Type == CrateType.Heavy)
                {
                    _currentSpeed = BaseSpeed / 2;
                    Hint = "Тяжелая коробка! Вы идете медленнее.";
                }
                else
                {
                    _currentSpeed = BaseSpeed;
                    Hint = crate.Type == CrateType.Fragile
                        ? "Хрупкая коробка! Не бросайте её!"
                        : "";
                }

                return;
            }
        }

        private void DropCrate()
        {
            if (_carriedCrate is null) return;

            CrateViewModel crate = _carriedCrate;
            Pallet? pallet = FindPallet(PlayerX, PlayerY);

            if (pallet is null && crate.Type == CrateType.Fragile)
            {
                Lives--;
                RemoveCarriedCrate();
                _dialogService.ShowWarning(
                    "Вы бросили хрупкую коробку! Она разбилась. -1 жизнь.",
                    "Осторожно!");

                if (Lives <= 0) EndLevel(false);
                return;
            }

            if (pallet is not null && pallet.Color == crate.Color)
            {
                RemoveCarriedCrate();
                CratesLeft--;
                Money += 50;
                _moneyEarned += 50;

                if (CratesLeft <= 0) EndLevel(true);
                return;
            }

            if (pallet is not null)
            {
                Lives--;
                Hint = "Неверная паллета! -1 жизнь.";
                RemoveCarriedCrate();

                if (Lives <= 0) EndLevel(false);
                return;
            }

            crate.IsCarried = false;
            crate.IsOnConveyor = false;
            crate.X = PlayerX;
            crate.Y = PlayerY;
            _carriedCrate = null;
            _currentSpeed = BaseSpeed;
        }

        private Pallet? FindPallet(double x, double y)
        {
            foreach (Pallet pallet in _pallets)
            {
                if (pallet.Contains(x, y)) return pallet;
            }

            return null;
        }

        private void RemoveCarriedCrate()
        {
            if (_carriedCrate is null) return;

            Crates.Remove(_carriedCrate);
            _carriedCrate = null;
            _currentSpeed = BaseSpeed;
        }

        private void EndLevel(bool isWin)
        {
            if (_isLevelCompleted || _isDisposed) return;

            _isLevelCompleted = true;
            _gameLoop.Stop();
            _secondTimer.Stop();

            _progress.Money = Money;
            if (isWin) _progress.CurrentLevel = Level + 1;

            _saveRepository.SaveGame(_progress);
            LevelCompleted?.Invoke(new LevelResult(isWin, Level, _moneyEarned, _progress));
        }

        private string CreateInitialHint()
        {
            if (_settings.SpecialCratesEnabled)
            {
                return $"Уровень {Level}: Берегите хрупкие (желтая рамка)! " +
                       "Тяжелые (серая рамка) замедляют.";
            }

            return $"Уровень {Level}: Распределите {_settings.CratesGoal} коробок!";
        }
    }
}
