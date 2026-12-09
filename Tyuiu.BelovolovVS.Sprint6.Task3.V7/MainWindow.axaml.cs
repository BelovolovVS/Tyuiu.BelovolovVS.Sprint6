using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using System;
using System.Text;
using Tyuiu.BelovolovVS.Sprint6.Task3.V7.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task3.V7
{
    public partial class MainWindow : Window
    {
        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5]
        {
            { 31, 25, -18, 12,  9 },
            {  6, 34,  -2,  2,-18 },
            { -5,  4,  27,  4, -1 },
            {  4, 15,  34, -6,-10 },
            {  0,  8,   5, 14,-17 }
        };

        public MainWindow()
        {
            InitializeComponent();
            textBoxMatrix.Text = MatrixToString(mtrx);
        }

        private string MatrixToString(int[,] matrix)
        {
            StringBuilder sb = new StringBuilder();
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sb.Append(matrix[i, j].ToString().PadLeft(5));
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private void ButtonDone_Click(object? sender, RoutedEventArgs e)
        {
            int[,] result = ds.Calculate(mtrx);
            textBoxResult.Text = MatrixToString(result);
        }

        private async void ButtonHelp_Click(object? sender, RoutedEventArgs e)
        {
            var okButton = new Button
            {
                Content = "OK",
                Width = 80,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            var messageBox = new Window
            {
                Title = "Сообщение",
                Width = 420,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                CanResize = false,
                Content = new StackPanel
                {
                    Margin = new Avalonia.Thickness(20),
                    Spacing = 20,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = "Таск 3 выполнил студент группы ПИНб-26-1 Беловолов В.С.",
                            TextWrapping = TextWrapping.Wrap
                        },
                        okButton
                    }
                }
            };

            okButton.Click += (s, args) => messageBox.Close();
            await messageBox.ShowDialog(this);
        }
    }
}