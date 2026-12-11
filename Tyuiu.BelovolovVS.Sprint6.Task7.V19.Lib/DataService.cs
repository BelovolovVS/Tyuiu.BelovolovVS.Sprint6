using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BelovolovVS.Sprint6.Task7.V19.Lib
{
    public class DataService : ISprint6Task7V19
    {
        public int[,] GetMatrix(string path)
        {
            string fileData = File.ReadAllText(path);

            fileData = fileData.Replace("\r\n", "\n");
            fileData = fileData.Replace('\r', '\n');

            string[] lines = fileData.Split(
                new char[] { '\n' },
                StringSplitOptions.RemoveEmptyEntries);

            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');

                if (line_r.Length != columns)
                {
                    throw new FormatException("Некорректная матрица.");
                }

                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] =
                        Convert.ToInt32(line_r[c].Trim());
                }
            }

            for (int c = 0; c < columns; c++)
            {
                if (arrayValues[1, c] % 2 == 0)
                {
                    arrayValues[1, c] = 2;
                }
            }

            return arrayValues;
        }
    }
}