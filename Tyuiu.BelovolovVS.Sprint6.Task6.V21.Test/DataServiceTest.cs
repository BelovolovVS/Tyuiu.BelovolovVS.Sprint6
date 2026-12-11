using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Tyuiu.BelovolovVS.Sprint6.Task6.V21.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task6.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask6V21.txt");
            File.WriteAllText(path, "apple grape banana grape fruit");

            DataService ds = new DataService();
            string res = ds.CollectTextFromFile(path);

            string wait = "grape grape";
            Assert.AreEqual(wait, res);

            File.Delete(path);
        }
    }
}