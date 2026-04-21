using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilityLayer.Helpers
{
    public class BasePage
    {
        private IWebDriver _driver;
        private WebDriverWait wait;
        public BasePage(IWebDriver driver)
        {
            this._driver = driver;
            wait = new WebDriverWait(driver,TimeSpan.FromSeconds(10));
        }
        protected void EnterText(string text,By Locator)
        {
            wait.Until(ExpectedConditions.ElementIsVisible(Locator)).SendKeys(text);
        }
        protected void ClickElement(By Locator)
        {

            wait.Until(ExpectedConditions.ElementToBeClickable(Locator)).Click();
        }
        protected bool isDisplayed(By Locator) {
            return wait.Until(ExpectedConditions.ElementIsVisible(Locator)).Displayed;
        }

        protected string GetText(By Locator)
        {
         return  wait.Until(ExpectedConditions.ElementIsVisible(Locator)).Text.Trim();
        }

        

    }
}
