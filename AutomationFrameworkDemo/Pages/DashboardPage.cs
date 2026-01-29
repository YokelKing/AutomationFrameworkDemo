using AutomationFrameworkDemo.Core;
using OpenQA.Selenium;

namespace AutomationFrameworkDemo.Pages
{
    public class DashboardPage
    {
        private readonly IWebDriver driver;

        public DashboardPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Locator hidden inside page
        private By logoutLink = By.CssSelector("a[href='/logout']");

        public bool IsUserLoggedIn()
        {
            try
            {
                var element = WaitHelper.ExplicitWait(driver, logoutLink, 10);
                return element.Displayed;
            }
            catch
            {
                return false;
            }
        }
    }

}
