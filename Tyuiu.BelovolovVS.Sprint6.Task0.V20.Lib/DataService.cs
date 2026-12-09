using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BelovolovVS.Sprint6.Task0.V20.Lib
{
    public class DataService : ISprint6Task0V20
    {
        public double Calculate(int x)
        {
            double y = (3 * Math.Pow(x, 4) + 1) / Math.Pow(x, 3);
            return Math.Round(y, 3);
        }
    }
}