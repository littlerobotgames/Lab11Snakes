using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab11_Snakes
{
    public class Cell
    {
        public bool HasApple = false;
        public int X;
        public int Y;
        public Cell(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
}
