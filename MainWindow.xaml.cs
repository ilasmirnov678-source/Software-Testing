using System;
using System.Windows;
using System.Windows.Controls;

namespace TriangleChecker
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SideATextBox.Text) ||
                string.IsNullOrWhiteSpace(SideBTextBox.Text) ||
                string.IsNullOrWhiteSpace(SideCTextBox.Text))
            {
                ResultTextBlock.Text = "Пожалуйста, заполните все поля";
                ResultTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (!int.TryParse(SideATextBox.Text, out int a) ||
                !int.TryParse(SideBTextBox.Text, out int b) ||
                !int.TryParse(SideCTextBox.Text, out int c))
            {
                ResultTextBlock.Text = "Пожалуйста, введите целые числа";
                ResultTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (a <= 0 || b <= 0 || c <= 0)
            {
                ResultTextBlock.Text = "Длины сторон должны быть положительными числами";
                ResultTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (a + b <= c || a + c <= b || b + c <= a)
            {
                ResultTextBlock.Text = "Треугольник с такими сторонами не существует";
                ResultTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            string triangleType = DetermineTriangleType(a, b, c);
            ResultTextBlock.Text = $"Это {triangleType} треугольник";
            ResultTextBlock.Foreground = System.Windows.Media.Brushes.Green;
        }

        private string DetermineTriangleType(int a, int b, int c)
        {
            if (a == b && b == c)
            {
                return "равносторонний";
            }
            else if (a == b || a == c || b == c)
            {
                return "равнобедренный";
            }
            else
            {
                return "разносторонний";
            }
        }

        private void SideBTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}