using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MazeGenerator_3_
{
    internal interface IMazeGenerator
    {
        Maze Generate(int numRows,int numCols, double complexity);
    }
}
