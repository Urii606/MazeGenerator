using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MazeGenerator_3_
{
    internal class MazeDrawing
    {
        private int cellSize;

        public MazeDrawing(int cellSize = 10)
        {
            this.cellSize = cellSize;
        }

        public void DrawMaze(Maze maze, Canvas canvas, Brush wallBrush, Brush pathBrush)
        {
            canvas.Children.Clear();
            for (int i = 0; i < maze.NumRows; i++)
            {
                for (int j = 0; j < maze.NumCols; j++)
                {
                    var cell = maze.Cells[i, j];
                    var rect = new Rectangle
                    { 
                        Width = cellSize,
                        Height = cellSize, 
                        StrokeThickness = 0,
                        SnapsToDevicePixels = true
                    };
                    rect.Fill = cell.Blocked ? wallBrush : pathBrush;
                    Canvas.SetLeft(rect, j * cellSize);
                    Canvas.SetTop(rect, i * cellSize);
                    canvas.Children.Add(rect);
                }
            }

            // малюємо старт і вихід окремо
            SetCellColor(canvas, maze.StartCell, Brushes.Green);
            SetCellColor(canvas, maze.ExitCell, Brushes.Red);
        }

        public void DrawSolution(List<Cell> solutionPath, Canvas canvas, Brush solutionBrush)
        {
            if (solutionPath == null) return;

            for (int i = 1; i < solutionPath.Count - 1; i++)
            {
                SetCellColor(canvas, solutionPath[i], solutionBrush);
            }
        }

        private void SetCellColor(Canvas canvas, Cell cell, Brush brush)
        {
            var rect = new Rectangle 
            { 
                Width = cellSize, 
                Height = cellSize,
                StrokeThickness = 0, 
                Fill = brush,
                SnapsToDevicePixels = true
            };
            Canvas.SetLeft(rect, cell.col * cellSize);
            Canvas.SetTop(rect, cell.row * cellSize);
            canvas.Children.Add(rect);
        }

    }
}
