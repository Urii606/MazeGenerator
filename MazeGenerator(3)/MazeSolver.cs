using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MazeGenerator_3_
{
    internal class MazeSolver : IMazeSolver
    {
        public List<Cell> Solve(Maze maze)
        {
            // черга для BFS
            var queue = new Queue<Cell>();

            // словник для відновлення шляху
            var cameFrom = new Dictionary<Cell, Cell>();

            //фінальний шляху
            var path = new List<Cell>();

            // додає стартову клітинку у чергу
            queue.Enqueue(maze.StartCell);
            cameFrom[maze.StartCell] = null;

            //BFS
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (current == maze.ExitCell)
                {
                    break;
                }

                // перевіряє сусідні клітинки
                foreach (var next in GetAdjacentCells(current, maze))
                {
                    // додає неперекриті та неперевірені сусіди
                    if (!next.Blocked && !cameFrom.ContainsKey(next))
                    {
                        queue.Enqueue(next);
                        cameFrom[next] = current;
                    }
                }
            }

            // відновлює шлях від виходу до входу
            Cell? cell = maze.ExitCell;
            while (cell != null)
            {
                path.Add(cell);
                cameFrom.TryGetValue(cell, out cell);
            }

            // змінює порядок шляху на вхід-вихід
            path.Reverse();
            return path;
        }

        private List<Cell> GetAdjacentCells(Cell cell, Maze maze)
        {
            //список суміжних клітинок
            var list = new List<Cell>();

            int[,] directions = { { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 } };

            // перебирає всі напрямки (вгору, вниз, вліво, вправо)
            for (int i = 0; i < directions.GetLength(0); i++)
            {
                int newRow = cell.row + directions[i, 0];
                int newCol = cell.col + directions[i, 1];

                // додає клітинку, якщо вона в межах лабіринту
                if (newRow >= 0 && newRow < maze.NumRows && newCol >= 0 && newCol < maze.NumCols)
                {
                    list.Add(maze.Cells[newRow, newCol]);
                }
            }

            return list;
        }
    }
}
