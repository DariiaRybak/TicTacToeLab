using System.Collections.ObjectModel;
using System.Windows.Input;
using System.ComponentModel;
namespace TicTacToeLab
{
    public class MainViewModel : INotifyPropertyChanged
    {

        public ObservableCollection<CellViewModel> Cells { get; }
            = new ObservableCollection<CellViewModel>();
        private readonly TicTacToeGame game = new TicTacToeGame();
        public ICommand NewGameCommand { get; }
        public ICommand MakeMoveCommand { get; }
        public event PropertyChangedEventHandler? PropertyChanged;
        private string status = "Ваш хід. Ви граєте хрестиками.";
        private DifficultyLevel selectedDifficulty = DifficultyLevel.Easy;

        public DifficultyLevel SelectedDifficulty
        {
            get
            {
                return selectedDifficulty;
            }
            set
            {
                if (selectedDifficulty == value)
                {
                    return;
                }

                selectedDifficulty = value;

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(SelectedDifficulty)));
            }
        }
        public string Status
        {
            get
            {
                return status;
            }
            private set
            {
                status = value;

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(Status)));
            }
        }
        public MainViewModel()
        {
#if DEBUG
            GameTests.CheckBlocking();
            GameTests.CheckComputerPriority();
            GameTests.CheckRowsAndColumns();
            GameTests.CheckDiagonals();
            GameTests.CheckDraw();
            GameTests.CheckMovesAndReset();
#endif
            MakeMoveCommand = new RelayCommand(MakeHumanMove);
            NewGameCommand = new RelayCommand(_ => StartNewGame());

            for (int row = 0; row < TicTacToeGame.Size; row++)
            {
                for (int column = 0; column < TicTacToeGame.Size; column++)
                {
                    Cells.Add(new CellViewModel(row, column));
                }
            }
        }
        private void MakeHumanMove(object? parameter)
        {
            if (parameter is not CellViewModel cell)
            {
                return;
            }

            bool moveAccepted = game.MakeMove(
                cell.Row,
                cell.Column,
                CellState.Cross);

            if (!moveAccepted)
            {
                return;
            }

            cell.Text = "X";
            MakeComputerMove();
            UpdateStatus();
            UpdateCellAvailability();
        }
        private void MakeComputerMove()
        {
            var move = game.ChooseComputerMove(SelectedDifficulty);

            if (move == null)
            {
                return;
            }

            int row = move.Value.Row;
            int column = move.Value.Column;

            bool moveAccepted = game.MakeMove(
                row,
                column,
                CellState.Nought);

            if (!moveAccepted)
            {
                return;
            }

            int index = row * TicTacToeGame.Size + column;

            Cells[index].Text = "O";
        }
        private void StartNewGame()
        {
            game.Reset();

            foreach (CellViewModel cell in Cells)
            {
                cell.Text = "";
            }
            UpdateStatus();
            UpdateCellAvailability();
        }
        private void UpdateStatus()
        {
            CellState winner = game.CheckWinner();

            if (winner == CellState.Cross)
            {
                Status = "Ви перемогли!";
            }
            else if (winner == CellState.Nought)
            {
                Status = "Комп’ютер переміг.";
            }
            else if (game.IsDraw())
            {
                Status = "Нічия!";
            }
            else
            {
                Status = "Ваш хід. Ви граєте хрестиками.";
            }
        }
        private void UpdateCellAvailability()
        {
            bool gameOver =
                game.CheckWinner() != CellState.Empty || game.IsDraw();

            foreach (CellViewModel cell in Cells)
            {
                bool isEmpty =
                    game.GetCell(cell.Row, cell.Column) == CellState.Empty;

                cell.IsAvailable = !gameOver && isEmpty;
            }
        }
    }
}