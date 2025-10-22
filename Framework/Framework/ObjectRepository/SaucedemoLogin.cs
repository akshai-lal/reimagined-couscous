using Framework.Actions;
using Framework.Utilities;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Framework.ObjectRepository
{
    public class SaucedemoLogin
    {
        private readonly IWebDriver driver;
        private readonly HomePage homepage;

        public SaucedemoLogin(IWebDriver driver)
        {
            this.driver = driver;
            this.homepage = new HomePage(driver);
        }

        private IWebElement usernameloc => driver.FindElement(By.XPath("//input[@id='user-name']"));
        private IWebElement passwordloc =>driver.FindElement(By.XPath("//input[@id='password']"));
        private IWebElement loginbutton => driver.FindElement(By.XPath("//input[@id='login-button']"));

        public Boolean login()
        {
            String usernametext = ConfigReader.Username;
            String passwordtext = ConfigReader.Password;
            Boolean flag = false;
            try
            {
                usernameloc.SendKeys(usernametext);
                passwordloc.SendKeys(passwordtext);
                loginbutton.Click();
                if(homepage.addtocartbutton.Displayed)
                {
                    flag = true;
                    Console.WriteLine("User is logged in");
                }
                
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception occured at login" + e);
            }
            return flag;
        }

        
    }
}
