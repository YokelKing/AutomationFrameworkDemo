using AutomationFrameworkDemo.Core;
using AutomationFrameworkDemo.Pages;
using AutomationFrameworkDemo.Utilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationFrameworkDemo.Tests
{
    [TestClass]
    public class UITests : BaseTest
    {
        [TestMethod]
        public void LoginTest()
        {
            Retry(() =>
            {
                extentTest.Info("Entering login credentials");

                LoginPage login = new LoginPage(driver);
                login.Login("tomsmith", "SuperSecretPassword!");

                extentTest.Info("Verifying successful login");
                Assert.IsTrue(driver.Url.Contains("secure"));
            });
        }

        [TestMethod]
        public void LoginTest_2()
        {
            Retry(() =>
            {
                extentTest.Info("Second UI test running in parallel");

                LoginPage login = new LoginPage(driver);
                login.Login("tomsmith", "SuperSecretPassword!");

                extentTest.Info("Verifying successful login");
                Assert.IsTrue(driver.Url.Contains("secure"));
            });
        }

        [TestMethod]
        [DynamicData(nameof(TestDataProvider.LoginData),typeof(TestDataProvider),DynamicDataSourceType.Method)]
        public void LoginTest_DataDriven( string testCase,string username,string password,string expectedResult)
        {
            {
                // 🔥 Create unique Extent test here
                extentTest = ExtentReportManager.CreateTest(
                    $"{nameof(LoginTest_DataDriven)}_{testCase}");

                Retry(() =>
                {
                    extentTest.Info($"Executing {testCase}");
                    extentTest.Info($"Username: {username}");
                    extentTest.Info($"Expected Result: {expectedResult}");

                    LoginPage login = new LoginPage(driver);
                    login.Login(username, password);

                    DashboardPage dashboard = new DashboardPage(driver);

                    if (expectedResult == "Success")
                    {
                        extentTest.Info("Valid login scenario");
                        Assert.IsTrue(dashboard.IsUserLoggedIn());
                    }
                    else
                    {
                        extentTest.Info("Invalid login scenario");
                        Assert.IsFalse(dashboard.IsUserLoggedIn());
                    }
                });
            }
        }



    }
}
