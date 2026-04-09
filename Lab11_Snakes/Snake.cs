using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab11_Snakes
{
    public class Snake
    {
        List<Cell> cells = new List<Cell>();
        Cell Head;
        Cell Tail;
        ConsoleColor Color = ConsoleColor.Green;
        Directions Direction = Directions.Up;
        Board gameboard;

        public Snake(int startX, int startY, int length, ConsoleColor color, Board board)
        {
            Tail = board.GetCell(startX, startY);

            Color = color;
            gameboard = board;

            for (int i = 1; i <= length; i++)
            {
                AddCell(gameboard.GetCell(startX, startY - i));
            }
        }
        public void Move()
        {
            Cell newCell = gameboard.GetCellInDir(Head, Direction);

            if (newCell != null)
            {
                if (HasCell(newCell))
                {
                    gameboard.Lose();
                }
                else
                {
                    AddCell(newCell);

                    if (!newCell.HasApple)
                    {
                        cells.RemoveAt(0);
                        Tail = cells[0];
                    }
                    else
                    {
                        newCell.HasApple = false;
                        gameboard.PlaceApple();
                    }
                }  
            }
            else
            {
                gameboard.Lose();
            }

            if (cells.Count == gameboard.Width *  gameboard.Height)
            {
                gameboard.Win();
            }
        }
        public void AddCell(Cell cell)
        {
            cells.Add(cell);
            Head = cell;
        }
        public void SetDirection(Directions dir)
        {
            Direction = dir;
        }
        public bool HasCell(Cell cell)
        {
            return cells.Contains(cell);
        }
        public void Draw()
        {
            Console.ForegroundColor = Color;

            for(int i = 0; i < cells.Count; i++)
            {
                Cell tempCell = cells[i];
                if (tempCell == Head)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                }
                Console.SetCursorPosition(tempCell.X, tempCell.Y);
                Console.Write("S");
            }
        }
    }
}
