
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilityLayer.Helpers;

namespace BusinessLogicLayer
{
    public  class HRMLoginPage : BasePage
    {
        private By Username = By.Name("username");
        private By Password = By.Name("password");
        private By Login_btn = By.XPath("//button[@type = 'submit']");
        private By Logo = By.XPath("//img[@alt='company-branding']");
        private By Dashboard = By.XPath("//h6[contains(., 'Das')]");
        private By invalidTextCreds = By.XPath("//p[contains(., 'Invalid credentials')]");

        private IWebDriver _driver;
        public HRMLoginPage(IWebDriver driver) : base(driver)
        {
            this._driver = driver;
        }
        public void VerifyLoginPage()
        {
            isDisplayed(Logo);
        }
        public void EnterUsername (string username)
        {
            EnterText(username,Username);
        }
        public void EnterPassword(string password)
        {
            EnterText(password,Password);
        }
        public void ClickLoginBtn()
        {
            ClickElement(Login_btn);
        }

        public void VerifyHomePage()
        {
          string actual =  GetText(Dashboard);
            //Assert.Equals(actual, "Dashboard");
            //Assert.AreEqual();
            



        }
        public void VerifyError()
        {
          string actual =   GetText(invalidTextCreds);
           
            //Assert.Equals(actual, "Invalid credentials");
        }
    }
}
