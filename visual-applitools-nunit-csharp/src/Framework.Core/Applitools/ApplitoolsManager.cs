using Applitools.Selenium;
using Applitools;
using OpenQA.Selenium;
using Framework.Core.Configuration;

namespace Framework.Core.Applitools
{
    public class ApplitoolsManager
    {
        public Eyes Eyes { get; private set; }
        private static Configuration _eyesConfig;

        static ApplitoolsManager()
        {
            _eyesConfig = new Configuration();
            _eyesConfig.SetApiKey(ConfigManager.Get("Applitools:ApiKey"));

            // Set batch to group tests together in the Applitools dashboard
            var batchInfo = new BatchInfo(ConfigManager.Get("Applitools:BatchName"));
            _eyesConfig.SetBatch(batchInfo);
        }

        public ApplitoolsManager()
        {
            Eyes = new Eyes();
            Eyes.SetConfiguration(_eyesConfig);
        }

        public void Open(IWebDriver driver, string testName)
        {
            string appName = ConfigManager.Get("Applitools:AppName");
            Eyes.Open(driver, appName, testName, new Applitools.RectangleSize(1200, 800));
        }

        public void CheckWindow(string tag)
        {
            Eyes.Check(Target.Window().Fully().WithName(tag));
        }

        public void Close()
        {
            Eyes.CloseAsync();
        }

        public void Abort()
        {
            Eyes.AbortIfNotClosed();
        }
    }
}
