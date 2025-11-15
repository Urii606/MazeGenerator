using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MazeGenerator_3_
{
    public partial class MainWindow : Window
    {
        private const int DefaultCellSize = 10;

        private IMazeGenerator generator;
        private IMazeSolver solver;
        private MazeDrawing mazeDraw;

        private Maze? maze;
        private List<Cell> solutionPath;

        public MainWindow()
        {
            InitializeComponent();

            mazeDraw = new MazeDrawing(DefaultCellSize);
            generator = new MazeGenerator();
            solver = new MazeSolver();
        }

        // зчитування та валідація налаштувань лабіринту
        private (int Size, double Complexity)? GetAndValidateSettings()
        {
            //валідація розмір лабіринту
            bool sizeValid = int.TryParse(MazeSizeTextBox.Text, out int size);
            if (!sizeValid || size <1 || size > 75)
            {
                MessageBox.Show("Неправильне значення розміру! Встановлено стандартне значення: 25.",
                    "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
                size = 25;
                MazeSizeTextBox.Text = size.ToString();
            }

            
            size = size % 2 == 0 ? size + 1 : size;

            //складність
            bool difficultyValid = int.TryParse(MazeDifficultyTextBox.Text, out int difficulty);
            if (!difficultyValid || difficulty < 1 || difficulty > 10)
            {
                MessageBox.Show("Неправильне значення складності! Встановлено стандартне значення: 5.",
                    "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
                difficulty = 5;
                MazeDifficultyTextBox.Text = difficulty.ToString();
            }

            double complexity = (double)difficulty / 10;

            // перевіряє кольори та встановлює стандартні, якщо вони збігаються
            if (ColorPickerWall.SelectedColor == ColorPickerPath.SelectedColor ||
                ColorPickerSolution.SelectedColor == ColorPickerWall.SelectedColor ||
                ColorPickerSolution.SelectedColor == ColorPickerPath.SelectedColor)
            {
                MessageBox.Show("Обрані кольори співпадають! Кольори будуть автоматично встановлені на стандартні.",
                    "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
                ColorPickerWall.SelectedColor = Colors.Black;
                ColorPickerPath.SelectedColor = Colors.White;
                ColorPickerSolution.SelectedColor = Colors.Blue;
            }

            return (size, complexity);
        }

        private void GenerateBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var settings = GetAndValidateSettings();
                if (settings == null) return;

                int size = settings.Value.Size;
                double complexity = settings.Value.Complexity;

                // створення нового лабіринту
                maze = generator.Generate(size, size, complexity);
                solutionPath = null;

                // змінює розмір вікна і canvas
                UpdateWindowAndCanvasSize(size);

                DrawMaze();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка під час генерації: {ex.Message}",
                    "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SolutionBtn_Click(object sender, RoutedEventArgs e)
        {
            if (maze == null)
            {
                MessageBox.Show("Спочатку згенеруйте лабіринт!",
                    "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                //рішення лабіринту
                solutionPath = solver.Solve(maze);

                DrawSolution();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка під час пошуку шляху: {ex.Message}",
                    "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // очищає canvas і скидає лабіринт
        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            MazeCanvas.Children.Clear();
            maze = null;
            solutionPath = null;
        }

        // зберігає canvas у PNG
        private void SavePngBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MazeCanvas == null || MazeCanvas.Children.Count == 0)
            {
                MessageBox.Show("Немає нічого для збереження...",
                    "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // готує діалог збереження
            SaveFileDialog dlg = new SaveFileDialog
            {
                Filter = "PNG Image|*.png",
                DefaultExt = "png",
                FileName = "maze.png"
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    // зберігає canvas у PNG
                    ImageSaver.SaveCanvasToPng(MazeCanvas, dlg.FileName);

                    MessageBox.Show($"Лабіринт збережено: {dlg.FileName}",
                        "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не вдалося зберегти PNG: {ex.Message}",
                        "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // змінює розмір canvas і вікна під розмір лабіринту
        private void UpdateWindowAndCanvasSize(int size)
        {
            int canvasPixels = size * DefaultCellSize;

            // встановлює розмір canvas
            MazeCanvas.Width = canvasPixels;
            MazeCanvas.Height = canvasPixels;

            // встановлює розмір вікна
            this.Width = Math.Max(700, canvasPixels + 500);
            this.Height = Math.Max(500, canvasPixels + 160);
        }

        private void DrawMaze()
        {
            Brush wallBrush = new SolidColorBrush(ColorPickerWall.SelectedColor ?? Colors.Black);
            Brush pathBrush = new SolidColorBrush(ColorPickerPath.SelectedColor ?? Colors.White);

            mazeDraw.DrawMaze(maze,MazeCanvas,wallBrush,pathBrush);
        }

        private void DrawSolution()
        {
            if (solutionPath == null || solutionPath.Count <= 2) return;

            Brush solveBrush = new SolidColorBrush(ColorPickerSolution.SelectedColor ?? Colors.Blue);

            mazeDraw.DrawSolution(solutionPath, MazeCanvas, solveBrush);
        }

    }
}
