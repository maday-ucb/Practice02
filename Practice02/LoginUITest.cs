using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace Practice02
{
    [TestClass]
    public class LoginUITests
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [TestInitialize]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://practicesoftwaretesting.com/auth/login");
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [TestCleanup]
        public void Teardown()
        {
            driver.Quit();
        }

        [TestMethod]
        public void Login_ValidCredentials_Dashboard()
        {
            driver.FindElement(By.Id("email")).SendKeys("customer@practicesoftwaretesting.com");
            driver.FindElement(By.Id("password")).SendKeys("welcome01");
            driver.FindElement(By.ClassName("btnSubmit")).Click();

            wait.Until(d => d.Url.Contains("/account"));
            Assert.IsTrue(driver.Url.Contains("/account"));
        }

        [TestMethod]
        public void Login_InvalidCredentials_ShowsError()
        {
            driver.FindElement(By.Id("email")).SendKeys("invalid@user.com");
            driver.FindElement(By.Id("password")).SendKeys("wrongpass");
            driver.FindElement(By.ClassName("btnSubmit")).Click();

            var error = wait.Until(d => d.FindElement(By.ClassName("help-block")));
            Assert.IsTrue(error.Text.Contains("Invalid email or password"));
        }

        [TestMethod]
        public void Login_MinCharacters_ShowsFormatError()
        {
            driver.FindElement(By.Id("email")).SendKeys("a");
            driver.FindElement(By.Id("password")).SendKeys("b");
            driver.FindElement(By.ClassName("btnSubmit")).Click();

            var error = wait.Until(d => d.FindElement(By.CssSelector(".alert-danger")));
            Assert.IsTrue(error.Text.Length > 0);
        }

        [TestMethod]
        public void Login_MaxCharacters_Valid()
        {
            string longEmail = new string('a', 40) + "@test.com";
            string longPass = new string('b', 50);
            driver.FindElement(By.Id("email")).SendKeys(longEmail);
            driver.FindElement(By.Id("password")).SendKeys(longPass);
            driver.FindElement(By.ClassName("btnSubmit")).Click();

            bool isDashboard = false, isError = false;
            try
            {
                wait.Until(d => d.Url.Contains("/account"));
                isDashboard = true;
            }
            catch (WebDriverTimeoutException)
            {
                isError = wait.Until(d => d.PageSource.Contains("Password length is invalid"));
            }
            Assert.IsTrue(isDashboard || isError);
        }

        [TestMethod]
        public void Login_AlreadyLoggedIn_Redirects()
        {
            driver.FindElement(By.Id("email")).SendKeys("customer@practicesoftwaretesting.com");
            driver.FindElement(By.Id("password")).SendKeys("welcome01");
            driver.FindElement(By.ClassName("btnSubmit")).Click();
            wait.Until(d => d.Url.Contains("/account"));

            driver.Navigate().GoToUrl("https://practicesoftwaretesting.com/auth/login");
            // Espera a que redirija o muestre mensaje
            wait.Until(d => d.Url.Contains("/account") || d.PageSource.Contains("already logged in"));
            Assert.IsTrue(driver.Url.Contains("/account") || driver.PageSource.Contains("already logged in"));
        }

        [TestMethod]
        public void Login_ConcurrentLogins_BothSucceed()
        {
            var driver2 = new ChromeDriver();
            var wait2 = new WebDriverWait(driver2, TimeSpan.FromSeconds(10));
            try
            {
                driver2.Navigate().GoToUrl("https://practicesoftwaretesting.com/auth/login");

                driver.FindElement(By.Id("email")).SendKeys("customer@practicesoftwaretesting.com");
                driver.FindElement(By.Id("password")).SendKeys("welcome01");

                driver2.FindElement(By.Id("email")).SendKeys("customer@practicesoftwaretesting.com");
                driver2.FindElement(By.Id("password")).SendKeys("welcome01");

                driver.FindElement(By.ClassName("btnSubmit")).Click();
                driver2.FindElement(By.ClassName("btnSubmit")).Click();

                wait.Until(d => d.Url.Contains("/account"));
                wait2.Until(d => d.Url.Contains("/account"));

                Assert.IsTrue(driver.Url.Contains("/account"));
                Assert.IsTrue(driver2.Url.Contains("/account"));
            }
            finally
            {
                driver2.Quit();
            }
        }
    }
}