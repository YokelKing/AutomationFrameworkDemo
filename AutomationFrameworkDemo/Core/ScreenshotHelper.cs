using OpenQA.Selenium;
using System;
using System.IO;

namespace AutomationFrameworkDemo.Core
{

    public class ScreenshotHelper
    {
        public static string Capture(IWebDriver driver, string testName)
        {
            string screenshotDir = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Screenshots"
            );

            if (!Directory.Exists(screenshotDir))
                Directory.CreateDirectory(screenshotDir);

            string filePath = Path.Combine(
                screenshotDir,
                $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png"
            );

            ITakesScreenshot ts = (ITakesScreenshot)driver;
            ts.GetScreenshot().SaveAsFile(filePath);

            return filePath;
        }
    }


}
