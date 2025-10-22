using Framework.ObjectRepository;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Actions
{
    public class homepageActions
    {
        private readonly HomePage home;
        private readonly IWebDriver driver;

        public homepageActions(IWebDriver driver)
        {
            this.driver = driver;
            home = new HomePage(driver);
        }
        public Boolean addtocartClick()
        {
            Boolean flag = false;
            try
            {
                home.addtocartbutton.Click();
                if(home.removebuttonget.Displayed)
                {
                    flag = true;
                    Console.WriteLine("Clicked on Add to cart");
                }
            }
            catch(Exception e)
            {
                Console.WriteLine("Exception occured at addtocartClick" + e.Message);
            }
            return flag;
        }

        public Boolean verifyBadgeIsDisplayed()
        {
            Boolean flag = false;
            try
            {
                if(home.addtocarticon.Displayed)
                {
                    flag = true;
                    Console.WriteLine("Number badge is showing");
                    Console.WriteLine("Adding to cart is working as expected");
                }
            }
            catch(Exception e)
            {
                Console.WriteLine("Exception occured at verifyBadgeIsDisplayed"+ e.Message);
            }
            return flag;
        }
    }
}
