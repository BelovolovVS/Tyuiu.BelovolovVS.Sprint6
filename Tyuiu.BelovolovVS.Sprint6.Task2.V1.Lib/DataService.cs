using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BelovolovVS.Sprint6.Task2.V1.Lib
{
    public class DataService : ISprint6Task2V1
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double y;
                
                if (2 - 2 * x == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Cos(x) + Math.Sin(x) / (2 - 2 * x) - 4 * x;
                    y = Math.Round(y, 2);
                }

                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}