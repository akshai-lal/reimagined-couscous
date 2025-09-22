using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;

namespace Framework.Steps
{
    [Binding]
    public sealed class Hooks1
    {
        public static WebDriver driver;

        [BeforeScenario]
        public void BeforeScenario()
        {
            driver=new ChromeDriver();
            driver.Navigate().GoToUrl("https://www.saucedemo.com/v1/");
            driver.Manage().Window.Maximize();
        }

        

        [AfterScenario]
        public void AfterScenario()
        {
            if (driver != null)
            {
                driver.Quit();
            }

        }
    }
}