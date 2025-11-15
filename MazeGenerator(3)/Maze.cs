using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MazeGenerator_3_
{
    internal class Maze
    {
        public Cell[,] Cells { get; set; }
        public int NumRows { get; set; }
        public int NumCols { get; set; }
        public Cell StartCell { get; set; }
        public Cell ExitCell { get; set; }

        public Maze(int numRows,int numCols)
        {
            NumRows = numRows;
            NumCols = numCols;
            Cells = new Cell[numRows, numCols];

            for(int i=0;i<numRows;i++)
            {
                for(int j=0;j<numCols;j++)
                {
                    Cells[i, j] = new Cell 
                    { 
                        row = i, col = j, Visited = false, Blocked = true
                    };
                }
            }
        }
    }
}
