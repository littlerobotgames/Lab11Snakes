using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Lab11_Snakes
{
    public enum Directions { Up, Down, Left, Right }
    public class Board
    {
        public int Width;
        public int Height;
        char Apple;
        Cell[,] cells;
        public Snake MainSnake;
        public bool Lost = false;
        public bool Playing = true;

        public Board(int width, int height, char apple)
        {
            Width = width;
            Height = height;
            Apple = apple;
            cells = new Cell[Width, Height];

            for (int x = 0; x <  Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    cells[x, y] = new Cell(x, y);
                }
            }

            CreateSnake(5, 5, ConsoleColor.Green);
            PlaceApple();
        }
        public void CreateSnake(int x, int y, ConsoleColor color)
        {
            MainSnake = new Snake(x, y, 3, color, this);
        }
        public Cell GetCell(int x, int y)
        {
            if (x >= 0  && y >= 0 && x < Width && y < Height)
            {
                return cells[x, y];
            }
            else
            {
                return null;
            }
        }
        public void PlaceApple()
        {
            bool goodCell = false;
            Random r = new Random();

            int tryX = 0;
            int tryY = 0;

            while(!goodCell)
            {
                goodCell = true;
                tryX = r.Next(Width);
                tryY = r.Next(Height);

                if (MainSnake.HasCell(GetCell(tryX, tryY)))
                {
                    goodCell = false;
                }
            }

            cells[tryX, tryY].HasApple = true;
        }
        public void Lose()
        {
            Lost = true;
            Playing = false;
        }
        public void Win()
        {
            Playing = false;
        }
        public Cell GetCellInDir(Cell startCell, Directions dir)
        {
            Cell tempCell = null;
            switch(dir)
            {
                case Directions.Up:
                    tempCell = GetCell(startCell.X, startCell.Y - 1);
                    break;
                case Directions.Right:
                    tempCell = GetCell(startCell.X + 1, startCell.Y);
                    break;
                case Directions.Down:
                    tempCell = GetCell(startCell.X, startCell.Y + 1);
                    break;
                case Directions.Left:
                    tempCell = GetCell(startCell.X - 1, startCell.Y);
                    break;
            }

            return tempCell;
        }
        public void Draw()
        {
            Console.Clear();

            Console.BackgroundColor = ConsoleColor.DarkGray;

            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    Console.Write(" ");
                }
                Console.WriteLine();
            }

            MainSnake.Draw();

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Cell tempCell = cells[x, y];

                    if (tempCell.HasApple)
                    {
                        Console.SetCursorPosition(x, y);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(Apple);
                    }
                }
            }

            Console.BackgroundColor = ConsoleColor.Black;
            Console.SetCursorPosition(0, Height + 2);

            if (!Playing)
            {
                if (!Lost)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Congrats! You've won!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Yikes... you've lost...");
                }
            }
        }
    }
}
