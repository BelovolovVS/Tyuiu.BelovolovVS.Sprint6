using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BelovolovVS.Sprint6.Task3.V7.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task3.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5]
            {
                { 31, 25, -18, 12,  9 },
                {  6, 34,  -2,  2,-18 },
                { -5,  4,  27,  4, -1 },
                {  4, 15,  34, -6,-10 },
                {  0,  8,   5, 14,-17 }
            };

            int[,] wait = new int[5, 5]
            {
                {  4, 15,  34, -6,-10 },
                {  6, 34,  -2,  2,-18 },
                { -5,  4,  27,  4, -1 },
                { 31, 25, -18, 12,  9 },
                {  0,  8,   5, 14,-17 }
            };

            int[,] res = ds.Calculate(matrix);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}