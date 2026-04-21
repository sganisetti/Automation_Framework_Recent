using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilityLayer.Helpers
{
    public static  class ScreenshotHelper
    {
        public static string CaptureScreenshot(IWebDriver driver, string scenarioName)
        {

            string FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");
            Directory.CreateDirectory(FolderPath);
            string FileName = $"{scenarioName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            string fullpath = Path.Combine(FolderPath, FileName);
            ITakesScreenshot ts = (ITakesScreenshot)driver;
            Screenshot ss = ts.GetScreenshot();
            ss.SaveAsFile(fullpath);
            return fullpath;
        }
    }
}
