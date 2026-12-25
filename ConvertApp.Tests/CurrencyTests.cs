using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using ConverterApp;

namespace ConvertApp.Tests
{
    [TestClass]
    public class CurrencyTests
    {
        [TestMethod]
        public void Login_Admin_ReturnsAdmin()
        {
            string role = Logic.CheckLogin("admin", "123");
            Assert.AreEqual("admin", role);
        }

        [TestMethod]
        public void CheckLogin_User_ReturnsUser()
        {
            string role = Logic.CheckLogin("user", "123");
            Assert.AreEqual("user", role);
        }

        [TestMethod]
        public void CheckLogin_WrongPassword_ReturnsNull()
        {
            string role = Logic.CheckLogin("admin", "wrong");
            Assert.IsNull(role);
        }

        [TestMethod]
        public void GetDefaultRates_ReturnsCorrectValues()
        {
            var rates = Logic.GetDefaultRates();

            Assert.AreEqual(1.0, rates["RUB"]);
            Assert.AreEqual(82.6705, rates["USD"]);
            Assert.AreEqual(89.07, rates["EUR"]);
        }

        [TestMethod]
        public void Convert_1200UsdToRub_Returns99204_60()
        {
            var rates = Logic.GetDefaultRates();

            double result = Logic.Convert(1200, "USD", "RUB", rates);

            Assert.AreEqual(99204.60, Math.Round(result, 2));
        }

        [TestMethod]
        public void CheckLogin_AdminExpectedAsUser_Fails()
        {
            string role = Logic.CheckLogin("admin", "123");
            Assert.AreEqual("user", role);
        }

        [TestMethod]
        public void Convert_NegativeAmount_WithoutExceptionCheck_Fails()
        {
            var rates = Logic.GetDefaultRates();

            double result = Logic.Convert(-50, "USD", "RUB", rates);
            Assert.IsTrue(result > 0);

        }
    }
}
