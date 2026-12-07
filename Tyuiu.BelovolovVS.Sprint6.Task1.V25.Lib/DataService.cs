using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BelovolovVS.Sprint6.Task1.V25.Lib
{
    public class DataService : ISprint6Task1V25
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double y;
                if (Math.Sin(x) - 2 == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (5 * x + 2.5) / (Math.Sin(x) - 2) + 2;
                    y = Math.Round(y, 2);
                }

                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}