using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MazeGenerator_3_
{
    internal class Cell
    {
        public int row;
        public int col;
        public bool Visited { get; set; }
        public bool Blocked { get; set; } // true - стіна, false - шлях
    }
}
