using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BelovolovVS.Sprint6.Task7.V19.Lib;
using System.IO;

namespace Tyuiu.BelovolovVS.Sprint6.Task7.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "InPutFileTask7V19.csv");

            File.WriteAllText(path,
                "1;2;3\n4;5;6\n7;8;9");

            DataService ds = new DataService();

            int[,] result = ds.GetMatrix(path);

            int[,] wait =
            {
                { 1, 2, 3 },
                { 2, 5, 2 },
                { 7, 8, 9 }
            };

            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    Assert.AreEqual(wait[r, c], result[r, c]);
                }
            }

            File.Delete(path);
        }
    }
}