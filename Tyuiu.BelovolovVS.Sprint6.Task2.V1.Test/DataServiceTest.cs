using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.BelovolovVS.Sprint6.Task2.V1.Lib;

namespace Tyuiu.BelovolovVS.Sprint6.Task2.V1.Test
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

            valueWaitArray[0] = 23.92;   
            valueWaitArray[1] = 18.97;   
            valueWaitArray[2] = 13.46;   
            valueWaitArray[3] = 7.96;    
            valueWaitArray[4] = 2.43;   
            valueWaitArray[5] = 0;       
            valueWaitArray[6] = -3.54;   
            valueWaitArray[7] = -9.05;   
            valueWaitArray[8] = -14.56;  
            valueWaitArray[9] = -20.07;  
            valueWaitArray[10] = -25.58; 

            double[] res = ds.GetMassFunction(startValue, stopValue);

            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}