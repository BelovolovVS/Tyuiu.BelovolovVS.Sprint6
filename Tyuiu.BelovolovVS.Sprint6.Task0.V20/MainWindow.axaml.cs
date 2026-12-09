using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using System;
using Tyuiu.BelovolovVS.Sprint6.Task0.V20.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task0.V20
{
    public partial class MainWindow : Window
    {
        DataService ds = new DataService();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonDone_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                int x = Convert.ToInt32(textBoxX.Text);
                double result = ds.Calculate(x);
                textBoxResult.Text = Convert.ToString(result);
            }
            catch
            {
                textBoxResult.Text = "Ошибка";
            }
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
                            Text = "Таск 0 выполнил студент группы ПИНб-26-1 Беловолов В.С.",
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