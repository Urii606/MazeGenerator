using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MazeGenerator_3_
{
    internal interface IMazeSolver
    {
        List<Cell> Solve(Maze maze);
    }
}
