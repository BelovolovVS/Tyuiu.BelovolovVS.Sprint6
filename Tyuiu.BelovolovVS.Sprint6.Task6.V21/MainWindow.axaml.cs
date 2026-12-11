using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Tyuiu.BelovolovVS.Sprint6.Task6.V21.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task6.V21
{
    public partial class MainWindow : Window
    {
        DataService ds = new DataService();
        string openFilePath = "";

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void ButtonOpen_Click(object? sender, RoutedEventArgs e)
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Открыть файл",
                AllowMultiple = false,
                FileTypeFilter = new[]
                {
                    new FilePickerFileType("Текстовые файлы") { Patterns = new[] { "*.txt" } },
                    new FilePickerFileType("Все файлы") { Patterns = new[] { "*.*" } }
                }
            });

            if (files.Count > 0)
            {
                openFilePath = files[0].Path.LocalPath;
                textBoxIn.Text = File.ReadAllText(openFilePath);
                buttonDone.IsEnabled = true;
            }
        }

        private void ButtonDone_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(openFilePath) || !File.Exists(openFilePath))
                {
                    textBoxOut.Text = "Сначала откройте файл";
                    return;
                }

                string result = ds.CollectTextFromFile(openFilePath);
                textBoxOut.Text = result;
            }
            catch (Exception ex)
            {
                textBoxOut.Text = "Ошибка: " + ex.Message;
            }
        }

        private async void ButtonHelp_Click(object? sender, RoutedEventArgs e)
        {
            var okButton = new Button { Content = "OK", Width = 80, HorizontalAlignment = HorizontalAlignment.Right };
            var msg = new Window
            {
                Title = "О программе",
                Width = 420,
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
                            Text = "Таск 6 выполнил студент группы ПИНб-26-1 Беловолов В.С.",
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