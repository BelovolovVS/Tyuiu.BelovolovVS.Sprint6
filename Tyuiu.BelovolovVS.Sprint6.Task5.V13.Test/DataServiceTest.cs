using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Tyuiu.BelovolovVS.Sprint6.Task5.V13.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task5.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask5V13.txt");
            
            File.WriteAllText(path, "12.345\n8.1\n9.999\n15\n-3.5\n4.567\n10\n7.2");

            DataService ds = new DataService();
            double[] res = ds.LoadFromDataFile(path);
            
            double[] wait = { 8.1, 9.999, -3.5, 4.567, 7.2 };

            CollectionAssert.AreEqual(wait, res);

            File.Delete(path);
        }
    }
}