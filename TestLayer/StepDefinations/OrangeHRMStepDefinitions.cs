using System;
using BusinessLogicLayer;
using OpenQA.Selenium;
using Reqnroll;

namespace TestLayer.StepDefinations
{
    [Binding]
    public class OrangeHRMStepDefinitions
    {
        IWebDriver driver;
        HRMLoginPage loginPage;
        public OrangeHRMStepDefinitions(ScenarioContext scenariocontext)
        {
            driver = scenariocontext.Get<IWebDriver>();
            loginPage = new HRMLoginPage(driver);
        }
        [Given("User Launches The Application")]
        public void GivenUserLaunchesTheApplication()
        {
            // loginPage.VerifyLoginPage();
            driver.Navigate().GoToUrl("https://opensource-demo.orangehrmlive.com");

        }

        [When("User Enters Username {string}")]
        public void WhenUserEntersUsername(string admin)
        {
            loginPage.EnterUsername(admin);
        }

        [When("User Enters Password {string}")]
        public void WhenUserEntersPassword(string p0)
        {
            loginPage.EnterPassword(p0);
        }

        [When("User Click on Login Button")]
        public void WhenUserClickOnLoginButton()
        {
            loginPage.ClickLoginBtn();
        }

        [Then("user verifys the HomePage")]
        public void ThenUserVerifysTheHomePage()
        {
           loginPage.VerifyHomePage();
        }

        [Then("user got an Error")]
        public void ThenUserGotAnError()
        {
           loginPage.VerifyError();
        }


    }
}
