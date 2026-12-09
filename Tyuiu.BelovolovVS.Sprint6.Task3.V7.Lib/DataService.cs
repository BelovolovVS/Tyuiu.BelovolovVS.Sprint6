using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BelovolovVS.Sprint6.Task3.V7.Lib
{
    public class DataService : ISprint6Task3V7
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            
            int[] column = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                column[i] = matrix[i, 3];
            }
            
            Array.Sort(column);
            
            for (int i = 0; i < rows; i++)
            {
                matrix[i, 3] = column[i];
            }

            return matrix;
        }
    }
}