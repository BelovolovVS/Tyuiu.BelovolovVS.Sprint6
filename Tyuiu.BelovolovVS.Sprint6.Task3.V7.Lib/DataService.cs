using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BelovolovVS.Sprint6.Task3.V7.Lib
{
    public class DataService : ISprint6Task3V7
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int[] indices = new int[rows];
            for (int i = 0; i < rows; i++)
                indices[i] = i;
            
            Array.Sort(indices, (a, b) => matrix[a, 3].CompareTo(matrix[b, 3]));

            int[,] result = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = matrix[indices[i], j];
                }
            }

            return result;
        }
    }
}