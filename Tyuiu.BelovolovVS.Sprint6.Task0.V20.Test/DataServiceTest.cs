using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BelovolovVS.Sprint6.Task0.V20.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task0.V20.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int x = 3;
            double wait = 9.037;
            double res = ds.Calculate(x);
            Assert.AreEqual(wait, res);
        }
    }
}