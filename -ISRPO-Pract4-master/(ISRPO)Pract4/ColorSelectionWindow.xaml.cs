using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace _ISRPO_Pract4
{
    public partial class ColorSelectionWindow : Window
    {
        public Color SelectedColor { get; private set; }

        public ColorSelectionWindow(string title, Color initialColor)
        {
            InitializeComponent();
            Title = title;
            SelectedColor = initialColor;
            InitializeColors();
            SelectInitialColor(initialColor);
        }

        private void InitializeColors()
        {
            var colors = new List<ColorInfo>
            {
                new ColorInfo("Желтый", Colors.Yellow),
                new ColorInfo("Синий", Colors.Blue),
                new ColorInfo("Красный", Colors.Red),
                new ColorInfo("Зеленый", Colors.Green),
                new ColorInfo("Фиолетовый", Colors.Purple),
                new ColorInfo("Оранжевый", Colors.Orange),
                new ColorInfo("Розовый", Colors.Pink),
                new ColorInfo("Коричневый", Colors.Brown),
                new ColorInfo("Черный", Colors.Black),
                new ColorInfo("Белый", Colors.White),
                new ColorInfo("Серый", Colors.Gray),
                new ColorInfo("Голубой", Colors.Cyan),
                new ColorInfo("Темно-синий", Colors.DarkBlue),
                new ColorInfo("Темно-зеленый", Colors.DarkGreen),
                new ColorInfo("Темно-красный", Colors.DarkRed),
                new ColorInfo("Золотой", Colors.Gold),
                new ColorInfo("Бирюзовый", Colors.Turquoise),
                new ColorInfo("Пурпурный", Colors.Magenta)
            };

            colorListBox.ItemsSource = colors;
        }

        private void SelectInitialColor(Color color)
        {
            var colorInfo = colorListBox.ItemsSource.Cast<ColorInfo>()
                                .FirstOrDefault(c => c.Color == color);
            if (colorInfo != null)
            {
                colorListBox.SelectedItem = colorInfo;
            }
        }

        private void ColorListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (colorListBox.SelectedItem is ColorInfo colorInfo)
            {
                SelectedColor = colorInfo.Color;
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

    public class ColorInfo
    {
        public string Name { get; set; }
        public Color Color { get; set; }
        public SolidColorBrush Brush => new SolidColorBrush(Color);

        public ColorInfo(string name, Color color)
        {
            Name = name;
            Color = color;
        }
    }
}
