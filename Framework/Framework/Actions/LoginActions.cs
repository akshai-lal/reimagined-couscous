using Framework.ObjectRepository;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Actions
{
    public class LoginActions
    {
        private readonly SaucedemoLogin loginpage;
        private readonly IWebDriver driver;


        public LoginActions(IWebDriver driver)
        {
            this.driver=driver;
            loginpage=new SaucedemoLogin(driver);
        }

        public Boolean performLogin()
        {
            return loginpage.login();
        }


    }
}
