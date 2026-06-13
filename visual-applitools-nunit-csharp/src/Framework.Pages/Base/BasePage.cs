using OpenQA.Selenium;

namespace Framework.Pages.Base
{
    public abstract class BasePage
    {
        protected IWebDriver Driver;
        protected BasePage(IWebDriver driver) { Driver = driver; }
    }
}
