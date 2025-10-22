using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V137.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.ObjectRepository
{
    public class HomePage
    {
        private readonly IWebDriver driver;

        public HomePage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private IWebElement addtocartsaucelabsbackpack => driver.FindElement(By.XPath("//div[text()='Sauce Labs Backpack']/../../following-sibling::div//button[text()='ADD TO CART']"));
        public IWebElement addtocartbutton => addtocartsaucelabsbackpack;
        private IWebElement addtocarticonnumber => driver.FindElement(By.XPath("//span[text()='1']"));

        public IWebElement addtocarticon => addtocarticonnumber;

        private IWebElement removebutton => driver.FindElement(By.XPath("//div[text()='Sauce Labs Backpack']/../../following-sibling::div//button[text()='REMOVE']"));
        public IWebElement removebuttonget => removebutton;




    }
}
