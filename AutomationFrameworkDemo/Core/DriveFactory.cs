using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;

namespace AutomationFrameworkDemo.Core
{
    

    public class DriverFactory
    {
        private static ThreadLocal<IWebDriver> driver = new ThreadLocal<IWebDriver>();

        public static IWebDriver GetDriver()
        {
            if (!driver.IsValueCreated)
            {
                ChromeOptions options = new ChromeOptions();
                options.AddArgument("start-maximized");

                driver.Value = new ChromeDriver(options);
            }

            return driver.Value;
        }

        public static void QuitDriver()
        {
            if (driver.IsValueCreated)
            {
                driver.Value.Quit();
                driver.Value.Dispose();
            }
        }
    }

}