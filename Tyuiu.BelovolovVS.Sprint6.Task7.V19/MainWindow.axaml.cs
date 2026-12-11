using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Data;
using Avalonia.Platform.Storage;
using System;
using System.IO;
using System.Collections.ObjectModel;
using Tyuiu.BelovolovVS.Sprint6.Task7.V19.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task7.V19
{
    public partial class MainWindow : Window
    {
        private DataService ds = new DataService();

        private string openFilePath = "";

        private int[,]? arrayValuesIn;
        private int[,]? arrayValuesOut;

        public MainWindow()
        {
            InitializeComponent();
        }

        // Загрузка исходной матрицы.
        private int[,] LoadFromFileData(string path)
        {
            string[] lines = File.ReadAllLines(path);

            if (lines.Length < 2)
            {
                throw new Exception("Матрица должна содержать минимум две строки.");
            }

            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');

                if (line_r.Length != columns)
                {
                    throw new Exception("Некорректная матрица.");
                }

                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] =
                        Convert.ToInt32(line_r[c].Trim());
                }
            }

            return arrayValues;
        }

        // Открытие входного файла.
        private async void ButtonOpen_Click(
            object? sender, RoutedEventArgs e)
        {
            try
            {
                var files = await StorageProvider.OpenFilePickerAsync(
                    new FilePickerOpenOptions
                    {
                        Title = "Открыть файл",
                        AllowMultiple = false,

                        FileTypeFilter = new[]
                        {
                            new FilePickerFileType("CSV файлы")
                            {
                                Patterns = new[] { "*.csv" }
                            }
                        }
                    });

                if (files.Count == 0)
                {
                    return;
                }

                string? path = files[0].TryGetLocalPath();

                if (string.IsNullOrEmpty(path))
                {
                    throw new Exception("Не удалось получить путь к файлу.");
                }

                openFilePath = path;

                arrayValuesIn = LoadFromFileData(openFilePath);
                arrayValuesOut = null;

                ShowMatrix(dataGridViewIn, arrayValuesIn);

                dataGridViewOut.ItemsSource = null;
                dataGridViewOut.Columns.Clear();

                buttonDone.IsEnabled = true;
                buttonSave.IsEnabled = false;

                textBlockStatus.Text = "Файл успешно загружен.";
            }
            catch (Exception ex)
            {
                textBlockStatus.Text = "Ошибка загрузки: " + ex.Message;
            }
        }

        // Выполнение задания.
        private void ButtonDone_Click(
            object? sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(openFilePath))
                {
                    textBlockStatus.Text = "Сначала откройте файл.";
                    return;
                }

                arrayValuesOut = ds.GetMatrix(openFilePath);

                ShowMatrix(dataGridViewOut, arrayValuesOut);

                buttonSave.IsEnabled = true;

                textBlockStatus.Text = "Обработка успешно выполнена.";
            }
            catch (Exception ex)
            {
                textBlockStatus.Text = "Ошибка обработки: " + ex.Message;
            }
        }

        // Сохранение результата.
        private async void ButtonSave_Click(
            object? sender, RoutedEventArgs e)
        {
            try
            {
                if (arrayValuesOut == null)
                {
                    return;
                }

                var file = await StorageProvider.SaveFilePickerAsync(
                    new FilePickerSaveOptions
                    {
                        Title = "Сохранить результат",
                        SuggestedFileName = "OutPutFileTask7.csv",
                        DefaultExtension = "csv",

                        FileTypeChoices = new[]
                        {
                            new FilePickerFileType("CSV файлы")
                            {
                                Patterns = new[] { "*.csv" }
                            }
                        }
                    });

                if (file == null)
                {
                    return;
                }

                string? path = file.TryGetLocalPath();

                if (string.IsNullOrEmpty(path))
                {
                    throw new Exception("Не удалось получить путь сохранения.");
                }

                using (StreamWriter writer = new StreamWriter(path))
                {
                    int rows = arrayValuesOut.GetLength(0);
                    int columns = arrayValuesOut.GetLength(1);

                    for (int r = 0; r < rows; r++)
                    {
                        string[] lineValues = new string[columns];

                        for (int c = 0; c < columns; c++)
                        {
                            lineValues[c] = arrayValuesOut[r, c].ToString();
                        }

                        writer.WriteLine(string.Join(";", lineValues));
                    }
                }

                textBlockStatus.Text = "Результат сохранён в файл.";
            }
            catch (Exception ex)
            {
                textBlockStatus.Text = "Ошибка сохранения: " + ex.Message;
            }
        }

        // Вывод матрицы в DataGrid.
        private void ShowMatrix(DataGrid grid, int[,] array)
        {
            int rows = array.GetLength(0);
            int columns = array.GetLength(1);

            grid.Columns.Clear();

            for (int c = 0; c < columns; c++)
            {
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = (c + 1).ToString(),
                    Binding = new Binding($"Values[{c}]"),
                    IsReadOnly = true
                });
            }

            ObservableCollection<MatrixRow> items =
                new ObservableCollection<MatrixRow>();

            for (int r = 0; r < rows; r++)
            {
                int[] values = new int[columns];

                for (int c = 0; c < columns; c++)
                {
                    values[c] = array[r, c];
                }

                items.Add(new MatrixRow(values));
            }

            grid.ItemsSource = items;
        }

        // Открытие справки.
        private void ButtonHelp_Click(
            object? sender, RoutedEventArgs e)
        {
            helpOverlay.IsVisible = true;
        }

        // Закрытие справки.
        private void ButtonHelpClose_Click(
            object? sender, RoutedEventArgs e)
        {
            helpOverlay.IsVisible = false;
        }
    }

    // Класс строки таблицы.
    public class MatrixRow
    {
        public int[] Values { get; set; }

        public MatrixRow(int[] values)
        {
            Values = values;
        }
    }
}