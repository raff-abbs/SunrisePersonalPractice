using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using PersonalSunriseProject.Drivers;
using PersonalSunriseProject.Drivers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalSunriseProject.StepDefinitions
{
    [Binding]
    public class LoginStepDefinition:WebDriverObject
    {
        public IWebDriver _driver;

        public LoginStepDefinition(WebDriverObject driver)
        {
            
            _driver = driver.driver;

        }

        [Given("User navigate to E-Flow login page")]
        public void GivenUserNavigateToE_FlowLoginPage()
        {
            _driver = new ChromeDriver();
            _driver.Url = "https://test.e-flow.app/public/login";
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        [When("User enters the correct credentials")]
        public void WhenUserEntersTheCorrectCredentials()
        {
            var username = _driver.FindElement(By.XPath("//input[@id='Username']"));
            username.SendKeys("testuser1");
            var nextbutton = _driver.FindElement(By.XPath("//*[@id='next-button']"));
            nextbutton.Click();
            var password = _driver.FindElement(By.XPath("//input[@id='Password']"));
            password.SendKeys("5unri5e!");
            var loginbutton = _driver.FindElement(By.XPath("//*[@id='login-button']"));
            loginbutton.Click();
        }

        [Then("User is logged in to E-Flow")]
        public void ThenUserIsLoggedInToE_Flow()
        {
            if (_driver.FindElement(By.XPath("//*[@title='Home']")).Displayed)
            {

               
               //Console.WriteLine("Passed");
                Assert.True(true);
                _driver.Close();


            }
            else
            {
                Assert.Fail();
                Console.WriteLine("Failed");
            }
        }

    }


}
