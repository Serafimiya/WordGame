using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _ISRPO_Pract4
{
    public partial class MainWindow : Window
    {
        private Color startColor = Colors.Yellow;
        private Color endColor = Colors.Blue;
        private int maxIterations = 4;
        private double cantorDistance = 20;

        public MainWindow()
        {
            InitializeComponent();
            InitializeControls();

            fractalCanvas.Loaded += (s, e) => DrawFractal();
        }

        private void InitializeControls()
        {
            fractalComboBox.Items.Add("Пифагорово дерево");
            fractalComboBox.Items.Add("Кривая Коха");
            fractalComboBox.Items.Add("Ковер Серпинского");
            fractalComboBox.Items.Add("Треугольник Серпинского");
            fractalComboBox.Items.Add("Множество Кантора");
            fractalComboBox.SelectedIndex = 0;

            iterationsTextBox.Text = maxIterations.ToString();
            distanceTextBox.Text = cantorDistance.ToString();
        }

        private void DrawFractal()
        {
            if (fractalCanvas == null || fractalCanvas.ActualWidth == 0 || fractalCanvas.ActualHeight == 0)
                return;

            fractalCanvas.Children.Clear();

            try
            {
                switch (fractalComboBox.SelectedIndex)
                {
                    case 0: DrawWindTree(); break;
                    case 1: DrawKoch(); break;
                    case 2: DrawSierpinskiCarpet(); break;
                    case 3: DrawSierpinskiTriangle(); break;
                    case 4: DrawCantorSet(); break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // 1. Пифагорово дерево
        private void DrawWindTree()
        {
            var startPoint = new Point(fractalCanvas.ActualWidth / 2, fractalCanvas.ActualHeight - 50);
            var trunkLength = Math.Min(fractalCanvas.ActualWidth, fractalCanvas.ActualHeight) * 0.15;
            DrawTreeBranch(startPoint, -90, trunkLength, maxIterations);
        }

        private void DrawTreeBranch(Point start, double angle, double length, int iteration)
        {
            if (iteration == 0 || length < 1) return;

            var rad = angle * Math.PI / 180;
            var endX = start.X + length * Math.Cos(rad);
            var endY = start.Y + length * Math.Sin(rad);
            var end = new Point(endX, endY);

            var line = new Line
            {
                X1 = start.X,
                Y1 = start.Y,
                X2 = end.X,
                Y2 = end.Y,
                Stroke = GetColorForIteration(maxIterations - iteration + 1),
                StrokeThickness = iteration
            };
            fractalCanvas.Children.Add(line);

            var newLength = length * 0.7;
            DrawTreeBranch(end, angle - 35, newLength, iteration - 1);
            DrawTreeBranch(end, angle + 20, newLength, iteration - 1);
        }

        // 2. Кривая Коха
        private void DrawKoch()
        {
            var startY = fractalCanvas.ActualHeight / 2;
            var startX = fractalCanvas.ActualWidth * 0.1;
            var endX = fractalCanvas.ActualWidth * 0.9;
            var start = new Point(startX, startY);
            var end = new Point(endX, startY);

            // Рисуем кривую Коха рекурсивно
            DrawKochCurve(start, end, maxIterations);
        }

        private void DrawKochCurve(Point p1, Point p2, int iter)
        {
            if (iter == 0)
            {
                // Базовый случай - рисуем прямую линию
                var line = new Line
                {
                    X1 = p1.X,
                    Y1 = p1.Y,
                    X2 = p2.X,
                    Y2 = p2.Y,
                    Stroke = GetColorForIteration(maxIterations),
                    StrokeThickness = 2
                };
                fractalCanvas.Children.Add(line);
                return;
            }

            // Вычисляем точки деления отрезка на 3 равные части
            var dx = (p2.X - p1.X) / 3;
            var dy = (p2.Y - p1.Y) / 3;

            var a = new Point(p1.X + dx, p1.Y + dy);
            var b = new Point(p1.X + 2 * dx, p1.Y + 2 * dy);

            // Вычисляем вершину равностороннего треугольника
            var angle = Math.Atan2(p2.Y - p1.Y, p2.X - p1.X);
            var length = Math.Sqrt(dx * dx + dy * dy);

            // Поворачиваем вектор на -60 градусов для построения треугольника
            var c = new Point(
                a.X + length * Math.Cos(angle - Math.PI / 3),
                a.Y + length * Math.Sin(angle - Math.PI / 3)
            );

            // Рекурсивно рисуем 4 отрезка:
            DrawKochCurve(p1, a, iter - 1);
            DrawKochCurve(a, c, iter - 1);
            DrawKochCurve(c, b, iter - 1);
            DrawKochCurve(b, p2, iter - 1);
        }

        // 3. Ковер Серпинского
        private void DrawSierpinskiCarpet()
        {
            var size = Math.Min(fractalCanvas.ActualWidth, fractalCanvas.ActualHeight) * 0.8;
            var x = (fractalCanvas.ActualWidth - size) / 2;
            var y = (fractalCanvas.ActualHeight - size) / 2;

            var background = new Rectangle
            {
                Width = size,
                Height = size,
                Fill = Brushes.White,
                Stroke = Brushes.Black
            };
            Canvas.SetLeft(background, x);
            Canvas.SetTop(background, y);
            fractalCanvas.Children.Add(background);

            DrawCarpet(x, y, size, maxIterations);
        }

        private void DrawCarpet(double x, double y, double size, int iteration)
        {
            if (iteration < 1) return;

            var newSize = size / 3;

            var center = new Rectangle
            {
                Width = newSize,
                Height = newSize,
                Fill = GetColorForIteration(iteration)
            };
            Canvas.SetLeft(center, x + newSize);
            Canvas.SetTop(center, y + newSize);
            fractalCanvas.Children.Add(center);

            if (iteration > 1)
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (i == 1 && j == 1) continue;

                        var newX = x + i * newSize;
                        var newY = y + j * newSize;
                        DrawCarpet(newX, newY, newSize, iteration - 1);
                    }
                }
            }
        }

        // 4. Треугольник Серпинского
        private void DrawSierpinskiTriangle()
        {
            var size = Math.Min(fractalCanvas.ActualWidth, fractalCanvas.ActualHeight) * 0.8;
            var centerX = fractalCanvas.ActualWidth / 2;
            var centerY = fractalCanvas.ActualHeight / 2;

            var top = new Point(centerX, centerY - size / 2);
            var left = new Point(centerX - size / 2, centerY + size / 2);
            var right = new Point(centerX + size / 2, centerY + size / 2);

            DrawSierpinski(top, left, right, maxIterations);
        }

        private void DrawSierpinski(Point p1, Point p2, Point p3, int iteration)
        {
            if (iteration == 1)
            {
                var polygon = new Polygon
                {
                    Points = new PointCollection { p1, p2, p3 },
                    Fill = GetColorForIteration(iteration),
                    Stroke = Brushes.Black
                };
                fractalCanvas.Children.Add(polygon);
                return;
            }

            var mid1 = new Point((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2);
            var mid2 = new Point((p2.X + p3.X) / 2, (p2.Y + p3.Y) / 2);
            var mid3 = new Point((p3.X + p1.X) / 2, (p3.Y + p1.Y) / 2);

            DrawSierpinski(p1, mid1, mid3, iteration - 1);
            DrawSierpinski(mid1, p2, mid2, iteration - 1);
            DrawSierpinski(mid3, mid2, p3, iteration - 1);
        }

        // 5. Множество Кантора
        private void DrawCantorSet()
        {
            var startY = 50;
            var startX = fractalCanvas.ActualWidth * 0.1;
            var endX = fractalCanvas.ActualWidth * 0.9;

            DrawCantorLine(startX, endX, startY, maxIterations, cantorDistance);
        }

        private void DrawCantorLine(double x1, double x2, double y, int iteration, double lineHeight)
        {
            if (iteration < 1) return;

            var line = new Line
            {
                X1 = x1,
                Y1 = y,
                X2 = x2,
                Y2 = y,
                Stroke = GetColorForIteration(iteration),
                StrokeThickness = 8
            };
            fractalCanvas.Children.Add(line);

            if (iteration > 1)
            {
                var length = x2 - x1;
                var segment = length / 3;

                DrawCantorLine(x1, x1 + segment, y + lineHeight, iteration - 1, lineHeight);
                DrawCantorLine(x2 - segment, x2, y + lineHeight, iteration - 1, lineHeight);
            }
        }

        private Brush GetColorForIteration(int iteration)
        {
            if (maxIterations == 1) return new SolidColorBrush(startColor);

            var ratio = (double)(iteration - 1) / (maxIterations - 1);
            var r = (byte)(startColor.R + (endColor.R - startColor.R) * ratio);
            var g = (byte)(startColor.G + (endColor.G - startColor.G) * ratio);
            var b = (byte)(startColor.B + (endColor.B - startColor.B) * ratio);

            return new SolidColorBrush(Color.FromRgb(r, g, b));
        }

        // Обработчики событий
        private void FractalComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (fractalComboBox.SelectedIndex == 4)
                cantorDistancePanel.Visibility = Visibility.Visible;
            else
                cantorDistancePanel.Visibility = Visibility.Collapsed;

            DrawFractal();
        }

        private void IterationsTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(iterationsTextBox.Text, out int iterations))
            {
                if (iterations >= 1 && iterations <= 4)
                {
                    maxIterations = iterations;
                    DrawFractal();
                }
                else
                {
                    MessageBox.Show("Количество итераций должно быть от 1 до 4", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    iterationsTextBox.Text = maxIterations.ToString();
                }
            }
            else if (!string.IsNullOrEmpty(iterationsTextBox.Text))
            {
                MessageBox.Show("Введите число от 1 до 4", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                iterationsTextBox.Text = maxIterations.ToString();
            }
        }

        private void DistanceTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            // Перерисовываем только при нажатии Enter
            if (e.Key == Key.Enter)
            {
                if (double.TryParse(distanceTextBox.Text, out double distance))
                {
                    if (distance >= 10 && distance <= 50)
                    {
                        cantorDistance = distance;
                        DrawFractal();
                    }
                    else
                    {
                        MessageBox.Show("Расстояние должно быть от 10 до 50", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Warning);
                        distanceTextBox.Text = cantorDistance.ToString();
                    }
                }
                else
                {
                    MessageBox.Show("Введите число от 10 до 50", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    distanceTextBox.Text = cantorDistance.ToString();
                }
            }
        }

        private void StartColorButton_Click(object sender, RoutedEventArgs e)
        {
            var colorWindow = new ColorSelectionWindow("Выберите начальный цвет", startColor);
            if (colorWindow.ShowDialog() == true)
            {
                startColor = colorWindow.SelectedColor;
                startColorButton.Background = new SolidColorBrush(startColor);
                DrawFractal();
            }
        }

        private void EndColorButton_Click(object sender, RoutedEventArgs e)
        {
            var colorWindow = new ColorSelectionWindow("Выберите конечный цвет", endColor);
            if (colorWindow.ShowDialog() == true)
            {
                endColor = colorWindow.SelectedColor;
                endColorButton.Background = new SolidColorBrush(endColor);
                DrawFractal();
            }
        }

        private void RedrawButton_Click(object sender, RoutedEventArgs e)
        {
            DrawFractal();
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DrawFractal();
        }
    }
}