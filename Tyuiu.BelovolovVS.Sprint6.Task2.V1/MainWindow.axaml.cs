using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Text;
using Tyuiu.BelovolovVS.Sprint6.Task2.V1.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task2.V1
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
                int startStep = Convert.ToInt32(textBoxStart.Text);
                int stopStep = Convert.ToInt32(textBoxStop.Text);

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("+----------+----------+");
                sb.AppendLine("|    X     |   F(X)   |");
                sb.AppendLine("+----------+----------+");

                for (int i = 0; i < valueArray.Length; i++)
                {
                    sb.AppendLine(string.Format("|{0,5:d}     |  {1,5:f2}   |", startStep, valueArray[i]));
                    startStep++;
                }

                sb.AppendLine("+----------+----------+");

                textBoxResult.Text = sb.ToString();
            }
            catch
            {
                textBoxResult.Text = "Ошибка: введены неверные данные";
            }
        }

        private void ButtonHelp_Click(object? sender, RoutedEventArgs e)
        {
            textBoxResult.Text = "Таск 2 выполнил студент группы ПИНб-26-1 Беловолов В.С.";
        }
    }
}