using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MazeGenerator_3_
{
    internal class MazeGenerator : IMazeGenerator
    {
        private Random random = new Random();
        private Maze maze;

        public Maze Generate(int numRows, int numCols, double complexity)
        {
            //новий лабіринт з заданими розмірами
            maze = new Maze(numRows, numCols);

            //стек для алгоритму DFS
            var stack = new Stack<Cell>();

            Cell startNode = maze.Cells[1, 1];
            stack.Push(startNode);
            startNode.Visited = true;
            startNode.Blocked = false;

            // генерація лабіринту
            while (stack.Count > 0)
            {
                Cell thisCell = stack.Peek();

                //неперевірені сусіди
                List<Cell> neighbourCells = GetNeighbourCells(thisCell);

                // перемішує сусідів залежно від складності
                for (int i = neighbourCells.Count - 1; i > 0; i--)
                {
                    if (random.NextDouble() < complexity)
                    {
                        int j = random.Next(i + 1);
                        var temp = neighbourCells[i];
                        neighbourCells[i] = neighbourCells[j];
                        neighbourCells[j] = temp;
                    }
                }

                if (neighbourCells.Count > 0)
                {
                    // вибирає першого сусіда та пробиває стіну
                    Cell nextCell = neighbourCells[0];
                    int midRow = thisCell.row + (nextCell.row - thisCell.row) / 2;
                    int midCol = thisCell.col + (nextCell.col - thisCell.col) / 2;
                    Cell wallCell = maze.Cells[midRow, midCol];

                    nextCell.Blocked = false;
                    wallCell.Blocked = false;

                    // додає сусіда у стек та позначає його відвіданим
                    stack.Push(nextCell);
                    nextCell.Visited = true;
                }
                else
                {
                    // якщо сусідів немає, повертається назад
                    stack.Pop();
                }
            }

            CreateEntranceAndExit();

            return maze;
        }

        private void CreateEntranceAndExit()
        {
            // шукає першу прохідну клітинку зліва для входу
            for (int i = 0; i < maze.NumRows; i++)
            {
                if (!maze.Cells[i, 1].Blocked)
                {
                    maze.Cells[i, 0].Blocked = false;
                    maze.StartCell = maze.Cells[i, 0];
                    break;
                }
            }

            // шукає першу прохідну клітинку справа для виходу
            for (int i = maze.NumRows - 1; i >= 0; i--)
            {
                if (!maze.Cells[i, maze.NumCols - 2].Blocked)
                {
                    maze.Cells[i, maze.NumCols - 1].Blocked = false;
                    maze.ExitCell = maze.Cells[i, maze.NumCols - 1];
                    break;
                }
            }
        }

        private List<Cell> GetNeighbourCells(Cell cell)
        {
            List<Cell> neighbourCells = new();
            int[,] direction = new int[,]
            {
                {-2, 0}, {2, 0}, {0, -2}, {0, 2} // верх, низ, ліво, право
            };

            // перевіряє сусідні клітинки
            for (int i = 0; i < direction.GetLength(0); i++)
            {
                int newRow = cell.row + direction[i, 0];
                int newCol = cell.col + direction[i, 1];

                // додає клітинку, якщо вона в межах лабіринту і не відвідана
                if (newRow >= 0 && newRow < maze.NumRows && newCol >= 0 && newCol < maze.NumCols &&
                    !maze.Cells[newRow, newCol].Visited)
                {
                    neighbourCells.Add(maze.Cells[newRow, newCol]);
                }
            }

            return neighbourCells;
        }
    }
}
