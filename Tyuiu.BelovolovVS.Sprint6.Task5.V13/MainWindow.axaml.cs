using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using Tyuiu.BelovolovVS.Sprint6.Task5.V13.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task5.V13
{
    public partial class MainWindow : Window
    {
        DataService ds = new DataService();
        string path = Path.Combine(Path.GetTempPath(), "InPutFileTask5V13.txt");

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonDone_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                if (!File.Exists(path))
                {
                    File.WriteAllText(path, "12.345\n8.1\n9.999\n15\n-3.5\n4.567\n10\n7.2\n3.14\n11.5");
                }

                double[] numsMass = ds.LoadFromDataFile(path);

                // Левый TextBox — таблица
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < numsMass.Length; i++)
                {
                    sb.AppendLine($"{i}\t{numsMass[i]}");
                }
                textBoxResult.Text = sb.ToString();

                // Правая часть — "диаграмма"
                StringBuilder graph = new StringBuilder();
                graph.AppendLine($"Найдено значений < 10: {numsMass.Length}\n");
                graph.AppendLine("Значения:");
                graph.AppendLine("─────────────────────");

                for (int i = 0; i < numsMass.Length; i++)
                {
                    int bars = (int)Math.Abs(numsMass[i] * 2);
                    if (bars > 30) bars = 30;
                    string bar = new string('█', bars);
                    graph.AppendLine($"{i,2}: {numsMass[i],8:F3}  {bar}");
                }

                textBoxGraphInfo.Text = graph.ToString();
            }
            catch (Exception ex)
            {
                textBoxResult.Text = "Ошибка: " + ex.Message;
            }
        }

        private void ButtonOpen_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                if (File.Exists(path))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = path,
                        UseShellExecute = true
                    });
                }
                else
                {
                    textBoxResult.Text = "Файл ещё не создан. Сначала нажмите «Выполнить».";
                }
            }
            catch
            {
                textBoxResult.Text = "Не удалось открыть файл";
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
                            Text = "Таск 5 выполнил студент группы ПИНб-26-1 Беловолов В.С.",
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