using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CompMath4GUI.Utils
{
    public class InputRow : INotifyPropertyChanged
    {
        private int _index;
        public int Index
        {
            get => _index;
            set { _index = value; OnPropertyChanged(); }
        }

        private string _x;
        public string X
        {
            get => _x;
            set { _x = value; OnPropertyChanged(); }
        }

        private string _y;
        public string Y
        {
            get => _y;
            set { _y = value; OnPropertyChanged(); }
        }

        private bool _hasError;
        public bool HasError
        {
            get => _hasError;
            set { _hasError = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
