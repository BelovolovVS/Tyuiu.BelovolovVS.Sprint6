using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using System;
using System.IO;
using System.Text;
using Tyuiu.BelovolovVS.Sprint6.Task4.V15.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task4.V15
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
                int startValue = Convert.ToInt32(textBoxStart.Text);
                int stopValue = Convert.ToInt32(textBoxStop.Text);

                double[] valueArray = ds.GetMassFunction(startValue, stopValue);

                textBoxResult.Text = "";
                StringBuilder sb = new StringBuilder();

                int x = startValue;
                for (int i = 0; i < valueArray.Length; i++)
                {
                    sb.AppendLine($"{valueArray[i]}");
                    x++;
                }

                textBoxResult.Text = sb.ToString();
                textBoxGraphInfo.Text = $"Построено точек: {valueArray.Length}\nДиапазон: [{startValue}; {stopValue}]";
            }
            catch
            {
                textBoxResult.Text = "Введены неверные данные";
            }
        }

        private async void ButtonSave_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V15.txt");
                File.WriteAllText(path, textBoxResult.Text);

                var okButton = new Button { Content = "OK", Width = 80, HorizontalAlignment = HorizontalAlignment.Right };
                var msg = new Window
                {
                    Title = "Сообщение",
                    Width = 480,
                    Height = 160,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    CanResize = false,
                    Content = new StackPanel
                    {
                        Margin = new Avalonia.Thickness(20),
                        Spacing = 15,
                        Children =
                        {
                            new TextBlock
                            {
                                Text = $"Файл сохранён:\n{path}",
                                TextWrapping = TextWrapping.Wrap
                            },
                            okButton
                        }
                    }
                };
                okButton.Click += (s, args) => msg.Close();
                await msg.ShowDialog(this);
            }
            catch
            {
                
            }
        }

        private async void ButtonHelp_Click(object? sender, RoutedEventArgs e)
        {
            var okButton = new Button { Content = "OK", Width = 80, HorizontalAlignment = HorizontalAlignment.Right };
            var msg = new Window
            {
                Title = "Сообщение",
                Width = 420,
                Height = 140,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                CanResize = false,
                Content = new StackPanel
                {
                    Margin = new Avalonia.Thickness(20),
                    Spacing = 15,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = "Таск 4 выполнил студент группы ПИНб-26-1 Беловолов В.С.",
                            TextWrapping = TextWrapping.Wrap
                        },
                        okButton
                    }
                }
            };
            okButton.Click += (s, args) => msg.Close();
            await msg.ShowDialog(this);
        }
    }
}