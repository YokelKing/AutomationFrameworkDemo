using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using AventStack.ExtentReports;

namespace AutomationFrameworkDemo.Core
{

    public class BaseTest
    {
        protected IWebDriver driver;
        protected AventStack.ExtentReports.ExtentTest extentTest;



        // ✅ MUST be public with getter & setter
        public TestContext TestContext { get; set; }

        // 🔹 Runs BEFORE each test
        [TestInitialize]
        public void Setup()
        {
            extentTest = ExtentReportManager.CreateTest(TestContext.TestName);
            extentTest.Info("Test Started");

            // Only UI tests get browser
            if (GetType().Name.Contains("UI"))
            {
                driver = DriverFactory.GetDriver();
                driver.Navigate().GoToUrl(ConfigReader.Get("baseUrl"));
            }
        }

        protected void Retry(Action action, int maxRetries = 2, int delayMs = 2000)
        {
            int attempt = 1;
            Exception lastException = null;

            while (attempt <= maxRetries + 1)
            {
                try
                {
                    extentTest?.Info($"🔁 Attempt {attempt} started");

                    action.Invoke();

                    extentTest?.Pass($"✅ Attempt {attempt} passed");
                    extentTest?.Info($"🎉 Test passed after {attempt} attempt(s)");

                    return; // ✅ success
                }
                catch (AssertFailedException ex)
                {
                    lastException = ex;

                    extentTest?.Fail($"❌ Attempt {attempt} failed");
                    extentTest?.Fail($"Reason: {ex.Message}");

                    if (attempt > maxRetries)
                    {
                        extentTest?.Fail(
                            $"🚫 Test failed after {attempt} attempt(s)");
                        throw; // final failure
                    }

                    extentTest?.Warning(
                        $"⚠ Retrying test... Next attempt: {attempt + 1}");

                    Thread.Sleep(delayMs);
                    attempt++;

                    if (driver != null)
                    {
                        string path = ScreenshotHelper.Capture(
                            driver, $"{TestContext.TestName}_Attempt_{attempt}");

                        extentTest?.AddScreenCaptureFromPath(path);
                    }
                }
            }

            // Safety net (should never hit)
            throw lastException;
        }



        // 🔹 Runs AFTER each test
        [TestCleanup]
        public void TearDown()
        {
            if (extentTest != null)
            {
                if (TestContext.CurrentTestOutcome == UnitTestOutcome.Passed)
                {
                    extentTest.Pass("Test Passed");
                }
                else if (TestContext.CurrentTestOutcome == UnitTestOutcome.Failed)
                {
                    if (driver != null)
                    {
                        string path = ScreenshotHelper.Capture(driver, TestContext.TestName);
                        extentTest.Fail("Test Failed")
                                  .AddScreenCaptureFromPath(path);
                    }
                    else
                    {
                        extentTest.Fail("Test Failed (API Test)");
                    }
                }
            }

            DriverFactory.QuitDriver();
        }


    }


}
