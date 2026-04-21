using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using UtilityLayer.Drivers;
using UtilityLayer.Helpers;

namespace TestLayer.Hooks
{
    [Binding]
    public sealed class Hooks1
    {
        IWebDriver _driver;
        private readonly ScenarioContext _scenariocontext;
        

        public Hooks1(ScenarioContext scenariocontext)
        {
            this._scenariocontext = scenariocontext;
           
            
        }
        [BeforeScenario]
        public void setup()
        {
            //var config = new ConfigurationBuilder()
            //   .SetBasePath(Directory.GetCurrentDirectory())
            //   .AddJsonFile("appsettings.json")
            //   .Build();
            string browsername = "chrome";
            IWebBrowser browser = WebDriverFactorycs.GetBrowser(browsername);
            _driver = browser.createDriver();
            // IWebDriver driver = new ChromeDriver();
             _scenariocontext.Set(_driver);
            //_scenariocontext["driver"] = _driver;
        }

        [AfterScenario]
        public void teardown()
        {
            //if (_scenariocontext.TestError != null)
           // {
                string scenarioname = _scenariocontext.ScenarioInfo.Title;
               ScreenshotHelper.CaptureScreenshot(_driver, scenarioname);
           // }
            _driver.Quit();
        }
    }
}