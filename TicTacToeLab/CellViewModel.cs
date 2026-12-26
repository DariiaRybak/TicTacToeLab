using System.ComponentModel;

namespace TicTacToeLab
{
    public class CellViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public int Row { get; }
        public int Column { get; }
        private string text = "";
        private bool isAvailable = true;

        public bool IsAvailable
        {
            get
            {
                return isAvailable;
            }
            set
            {
                if (isAvailable == value)
                {
                    return;
                }

                isAvailable = value;

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(IsAvailable)));
            }
        }
        public string Text
        {
            get
            {
                return text;
            }
            set
            {
                if (text == value)
                {
                    return;
                }

                text = value;

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(Text)));
            }
        }

        public CellViewModel(int row, int column)
        {
            Row = row;
            Column = column;
        }

    }
}