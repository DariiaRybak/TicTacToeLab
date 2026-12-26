using System;

namespace TicTacToeLab
{
    public static class GameTests
    {
        public static void CheckComputerPriority()
        {
            TicTacToeGame testGame = new TicTacToeGame();

            testGame.MakeMove(0, 0, CellState.Cross);
            testGame.MakeMove(1, 0, CellState.Nought);
            testGame.MakeMove(0, 1, CellState.Cross);
            testGame.MakeMove(1, 1, CellState.Nought);
            testGame.MakeMove(2, 2, CellState.Cross);

            var move = testGame.ChooseComputerMove(
                DifficultyLevel.Hard);

            if (move == null)
            {
                throw new InvalidOperationException(
                    "Перевірку не пройдено: комп’ютер не обрав хід.");
            }

            if (move.Value.Row != 1 || move.Value.Column != 2)
            {
                throw new InvalidOperationException(
                    "Перевірку не пройдено: комп’ютер мав виграти ходом (1, 2).");
            }

            System.Diagnostics.Debug.WriteLine(
                "Перевірку пріоритету перемоги пройдено.");
        }
        public static void CheckRowsAndColumns()
        {
            for (int row = 0; row < TicTacToeGame.Size; row++)
            {
                TicTacToeGame testGame = new TicTacToeGame();

                for (int column = 0; column < TicTacToeGame.Size; column++)
                {
                    bool accepted = testGame.MakeMove(
                        row, column, CellState.Cross);

                    if (!accepted)
                    {
                        throw new InvalidOperationException(
                            $"Не вдалося підготувати рядок {row}.");
                    }
                }

                if (testGame.CheckWinner() != CellState.Cross)
                {
                    throw new InvalidOperationException(
                        $"Не визначено перемогу в рядку {row}.");
                }
            }

            for (int column = 0; column < TicTacToeGame.Size; column++)
            {
                TicTacToeGame testGame = new TicTacToeGame();

                for (int row = 0; row < TicTacToeGame.Size; row++)
                {
                    bool accepted = testGame.MakeMove(
                        row, column, CellState.Nought);

                    if (!accepted)
                    {
                        throw new InvalidOperationException(
                            $"Не вдалося підготувати стовпець {column}.");
                    }
                }

                if (testGame.CheckWinner() != CellState.Nought)
                {
                    throw new InvalidOperationException(
                        $"Не визначено перемогу в стовпці {column}.");
                }
            }

            System.Diagnostics.Debug.WriteLine(
                "Перевірку всіх рядків і стовпців пройдено.");
        }
        public static void CheckDiagonals()
        {
            TicTacToeGame mainDiagonal = new TicTacToeGame();
            TicTacToeGame otherDiagonal = new TicTacToeGame();

            for (int i = 0; i < TicTacToeGame.Size; i++)
            {
                bool firstAccepted = mainDiagonal.MakeMove(
                    i, i, CellState.Cross);

                bool secondAccepted = otherDiagonal.MakeMove(
                    i, TicTacToeGame.Size - 1 - i, CellState.Nought);

                if (!firstAccepted || !secondAccepted)
                {
                    throw new InvalidOperationException(
                        "Не вдалося підготувати діагоналі.");
                }
            }

            if (mainDiagonal.CheckWinner() != CellState.Cross)
            {
                throw new InvalidOperationException(
                    "Не визначено перемогу на головній діагоналі.");
            }

            if (otherDiagonal.CheckWinner() != CellState.Nought)
            {
                throw new InvalidOperationException(
                    "Не визначено перемогу на побічній діагоналі.");
            }

            System.Diagnostics.Debug.WriteLine(
                "Перевірку обох діагоналей пройдено.");
        }
        public static void CheckDraw()
        {
            TicTacToeGame testGame = new TicTacToeGame();

            if (testGame.IsDraw())
            {
                throw new InvalidOperationException(
                    "Порожнє поле помилково визначено як нічию.");
            }

            (int Row, int Column)[] moves =
            {
        (0, 0),
        (0, 1),
        (0, 2),
        (1, 1),
        (1, 0),
        (1, 2),
        (2, 1),
        (2, 0),
        (2, 2)
    };

            for (int i = 0; i < moves.Length; i++)
            {
                CellState player = i % 2 == 0
                    ? CellState.Cross
                    : CellState.Nought;

                bool accepted = testGame.MakeMove(
                    moves[i].Row, moves[i].Column, player);

                if (!accepted)
                {
                    throw new InvalidOperationException(
                        $"Не вдалося виконати тестовий хід {i + 1}.");
                }

                if (i < moves.Length - 1 && testGame.IsDraw())
                {
                    throw new InvalidOperationException(
                        "Нічию визначено до заповнення поля.");
                }
            }

            if (testGame.CheckWinner() != CellState.Empty ||
                !testGame.IsDraw())
            {
                throw new InvalidOperationException(
                    "Неправильно визначено нічию на заповненому полі.");
            }

            System.Diagnostics.Debug.WriteLine(
                "Перевірку нічиєї пройдено.");
        }
        public static void CheckBlocking()
        {
            TicTacToeGame testGame = new TicTacToeGame();

            bool prepared =
                testGame.MakeMove(0, 0, CellState.Cross) &&
                testGame.MakeMove(1, 1, CellState.Nought) &&
                testGame.MakeMove(0, 1, CellState.Cross);

            if (!prepared)
            {
                throw new InvalidOperationException(
                    "Не вдалося підготувати поле для перевірки блокування.");
            }

            var move = testGame.ChooseComputerMove(
                DifficultyLevel.Medium);

            if (move == null)
            {
                throw new InvalidOperationException(
                    "Комп’ютер не обрав хід для блокування.");
            }

            if (move.Value.Row != 0 || move.Value.Column != 2)
            {
                throw new InvalidOperationException(
                    "Комп’ютер мав заблокувати клітинку (0, 2).");
            }

            if (testGame.GetCell(0, 2) != CellState.Empty)
            {
                throw new InvalidOperationException(
                    "Вибір ходу не повинен змінювати ігрове поле.");
            }

            System.Diagnostics.Debug.WriteLine(
                "Перевірку блокування перемоги людини пройдено.");
        }
        public static void CheckMovesAndReset()
        {
            TicTacToeGame testGame = new TicTacToeGame();

            bool firstMove = testGame.MakeMove(0, 0, CellState.Cross);
            bool repeatedMove = testGame.MakeMove(0, 0, CellState.Nought);

            if (!firstMove || repeatedMove ||
                testGame.GetCell(0, 0) != CellState.Cross)
            {
                throw new InvalidOperationException(
                    "Неправильно оброблено хід у зайняту клітинку.");
            }

            if (testGame.MakeMove(-1, 0, CellState.Cross) ||
                testGame.MakeMove(TicTacToeGame.Size, 0, CellState.Cross) ||
                testGame.MakeMove(0, -1, CellState.Cross) ||
                testGame.MakeMove(0, TicTacToeGame.Size, CellState.Cross))
            {
                throw new InvalidOperationException(
                    "Дозволено хід за межі поля.");
            }

            if (testGame.MakeMove(1, 1, CellState.Empty))
            {
                throw new InvalidOperationException(
                    "Дозволено хід порожнім символом.");
            }

            bool prepared =
                testGame.MakeMove(1, 0, CellState.Nought) &&
                testGame.MakeMove(0, 1, CellState.Cross) &&
                testGame.MakeMove(1, 1, CellState.Nought) &&
                testGame.MakeMove(0, 2, CellState.Cross);

            if (!prepared || testGame.CheckWinner() != CellState.Cross)
            {
                throw new InvalidOperationException(
                    "Не вдалося підготувати завершену гру.");
            }

            if (testGame.MakeMove(2, 2, CellState.Nought))
            {
                throw new InvalidOperationException(
                    "Дозволено хід після перемоги.");
            }

            testGame.Reset();

            for (int row = 0; row < TicTacToeGame.Size; row++)
            {
                for (int column = 0; column < TicTacToeGame.Size; column++)
                {
                    if (testGame.GetCell(row, column) != CellState.Empty)
                    {
                        throw new InvalidOperationException(
                            "Після очищення залишилася зайнята клітинка.");
                    }
                }
            }

            if (testGame.CheckWinner() != CellState.Empty ||
                testGame.IsDraw() ||
                testGame.GetAvailableMoves().Count !=
                    TicTacToeGame.Size * TicTacToeGame.Size)
            {
                throw new InvalidOperationException(
                    "Після очищення стан гри неправильний.");
            }

            if (!testGame.MakeMove(0, 0, CellState.Cross))
            {
                throw new InvalidOperationException(
                    "Після очищення неможливо зробити новий хід.");
            }

            System.Diagnostics.Debug.WriteLine(
                "Перевірку заборонених ходів і нової гри пройдено.");
        }
    }
}