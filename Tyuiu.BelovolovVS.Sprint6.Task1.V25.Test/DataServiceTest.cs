using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.BelovolovVS.Sprint6.Task1.V25.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task1.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            int len = stopValue - startValue + 1;

            double[] valueWaitArray = new double[len];

            valueWaitArray[0] = -0.72;   

            double[] res = new double[len];
            res = ds.GetMassFunction(startValue, stopValue);
            
            Assert.AreEqual(len, res.Length);
        }
    }
}