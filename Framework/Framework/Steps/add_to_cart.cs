using Framework.Actions;
using OpenQA.Selenium;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Steps
{
    [Binding]
    public class AddToCart
    {

        [Given("User is logged in to the application")]
        public void GivenUserIsLoggedInToTheApplicationWithAnd()
        {
            IWebDriver driver = Hooks1.driver;
            LoginActions login = new LoginActions(driver);
            Assert.IsTrue(login.performLogin(), "Unable to loggin");
            
        }

        [When("Clicks on Add to cart on Sauce Labs Backpack item")]
        public void WhenClicksOnAddToCartOnSauceLabsBackpackItem()
        {
            IWebDriver driver = Hooks1.driver;
            homepageActions homepage = new homepageActions(driver);
            Assert.IsTrue(homepage.addtocartClick(), "Unable to click on the add to cart button");
        }

        [Then("Verify that count is displayed near the cart icon")]
        public void ThenVerifyThatCountIsDisplayedNearTheCartIcon()
        {
            IWebDriver driver = Hooks1.driver;
            homepageActions homepage = new homepageActions(driver);
            Assert.IsTrue(homepage.verifyBadgeIsDisplayed(), "Icon is not displayed");
        }

    }
}
