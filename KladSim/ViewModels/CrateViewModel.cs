using KladSim.Models;

namespace KladSim.ViewModels
{
    public class CrateViewModel : ObservableObject
    {
        private readonly Crate _crate;

        public CrateViewModel(Crate crate)
        {
            _crate = crate;
        }

        public CrateColor Color => _crate.Color;
        public CrateType Type => _crate.Type;

        public double X
        {
            get => _crate.X;
            set
            {
                if (_crate.X.Equals(value)) return;
                _crate.X = value;
                OnPropertyChanged();
            }
        }

        public double Y
        {
            get => _crate.Y;
            set
            {
                if (_crate.Y.Equals(value)) return;
                _crate.Y = value;
                OnPropertyChanged();
            }
        }

        public bool IsCarried
        {
            get => _crate.IsCarried;
            set
            {
                if (_crate.IsCarried == value) return;
                _crate.IsCarried = value;
                OnPropertyChanged();
            }
        }

        public bool IsOnConveyor
        {
            get => _crate.IsOnConveyor;
            set
            {
                if (_crate.IsOnConveyor == value) return;
                _crate.IsOnConveyor = value;
                OnPropertyChanged();
            }
        }
    }
}
