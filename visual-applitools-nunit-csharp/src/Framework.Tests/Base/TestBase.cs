using NUnit.Framework;
using OpenQA.Selenium;
using Framework.Core.Driver;
using Framework.Core.Applitools;
using Framework.Core.Configuration;

namespace Framework.Tests.Base
{
    public class TestBase
    {
        protected IWebDriver Driver;
        protected ApplitoolsManager VisualAI;

        [SetUp]
        public void Setup()
        {
            // Initialize Driver
            Driver = DriverFactory.InitializeDriver(TestContext.CurrentContext.Test.Name);
            Driver.Manage().Window.Maximize();
            Driver.Navigate().GoToUrl(ConfigManager.Get("Url"));

            // Initialize Applitools Eyes
            VisualAI = new ApplitoolsManager();
            VisualAI.Open(Driver, TestContext.CurrentContext.Test.Name);
        }

        [TearDown]
        public void Teardown()
        {
            // Close Applitools
            try {
                VisualAI.Close();
            } 
            finally {
                VisualAI.Abort();
                Driver?.Quit();
                Driver?.Dispose();
            }
        }
    }
}
