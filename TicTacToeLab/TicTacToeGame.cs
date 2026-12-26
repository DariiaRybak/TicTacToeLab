using System;
using System.Collections.Generic;
using System.Text;

namespace TicTacToeLab
{
    public class TicTacToeGame
    {
        public const int Size = 3;

        private readonly CellState[,] board =
            new CellState[Size, Size];

        public CellState GetCell(int row, int column)
        {
            return board[row, column];
        }
        public bool MakeMove(int row, int column, CellState player)
        {
            if (CheckWinner() != CellState.Empty || IsDraw())
            {
                return false;
            }

            if (row < 0 || row >= Size ||
                column < 0 || column >= Size)
            {
                return false;
            }

            if (player != CellState.Cross && player != CellState.Nought)
            {
                return false;
            }

            if (board[row, column] != CellState.Empty)
            {
                return false;
            }

            board[row, column] = player;
            return true;
        }
        
        private CellState CheckLine(
    int startRow,
    int startColumn,
    int rowStep,
    int columnStep)
        {
            CellState first = board[startRow, startColumn];

            if (first == CellState.Empty)
            {
                return CellState.Empty;
            }

            for (int i = 1; i < Size; i++)
            {
                int row = startRow + i * rowStep;
                int column = startColumn + i * columnStep;

                if (board[row, column] != first)
                {
                    return CellState.Empty;
                }
            }

            return first;
        }
        public CellState CheckWinner()
        {
            for (int i = 0; i < Size; i++)
            {
                CellState rowWinner = CheckLine(i, 0, 0, 1);

                if (rowWinner != CellState.Empty)
                {
                    return rowWinner;
                }

                CellState columnWinner = CheckLine(0, i, 1, 0);

                if (columnWinner != CellState.Empty)
                {
                    return columnWinner;
                }
            }

            CellState diagonalWinner = CheckLine(0, 0, 1, 1);

            if (diagonalWinner != CellState.Empty)
            {
                return diagonalWinner;
            }

            CellState otherDiagonalWinner =
                CheckLine(0, Size - 1, 1, -1);

            return otherDiagonalWinner;
        }
        public bool IsDraw()
        {
            if (CheckWinner() != CellState.Empty)
            {
                return false;
            }

            for (int row = 0; row < Size; row++)
            {
                for (int column = 0; column < Size; column++)
                {
                    if (board[row, column] == CellState.Empty)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
        public List<(int Row, int Column)> GetAvailableMoves()
        {
            List<(int Row, int Column)> moves =
                new List<(int Row, int Column)>();

            if (CheckWinner() != CellState.Empty || IsDraw())
            {
                return moves;
            }

            for (int row = 0; row < Size; row++)
            {
                for (int column = 0; column < Size; column++)
                {
                    if (board[row, column] == CellState.Empty)
                    {
                        moves.Add((row, column));
                    }
                }
            }

            return moves;
        }
        public (int Row, int Column)? ChooseComputerMove(
            DifficultyLevel difficulty = DifficultyLevel.Easy)
        {
            var moves = GetAvailableMoves();

            if (moves.Count == 0)
            {
                return null;
            }

            if (difficulty == DifficultyLevel.Hard)
            {
                var winningMove = FindWinningMove(CellState.Nought);

                if (winningMove != null)
                {
                    return winningMove;
                }
            }

            if (difficulty == DifficultyLevel.Medium ||
                difficulty == DifficultyLevel.Hard)
            {
                var blockingMove = FindWinningMove(CellState.Cross);

                if (blockingMove != null)
                {
                    return blockingMove;
                }
            }

            int index = Random.Shared.Next(moves.Count);

            return moves[index];
        }
        private (int Row, int Column)? FindWinningMove(CellState player)
        {
            var moves = GetAvailableMoves();

            foreach (var move in moves)
            {
                board[move.Row, move.Column] = player;

                bool wins = CheckWinner() == player;

                board[move.Row, move.Column] = CellState.Empty;

                if (wins)
                {
                    return move;
                }
            }

            return null;
        }
        public void Reset()
        {
            for (int row = 0; row < Size; row++)
            {
                for (int column = 0; column < Size; column++)
                {
                    board[row, column] = CellState.Empty;
                }
            }
        }
    }
}
