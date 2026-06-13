using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Framework.Core.Driver
{
    public class DriverFactory
    {
        public static IWebDriver InitializeDriver(string testName)
        {
            // Expandable for BrowserStack or other remote grids
            return new ChromeDriver();
        }
    }
}
