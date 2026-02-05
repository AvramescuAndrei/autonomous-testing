using System.Threading;
using TPS_Sapt_8.PageObjectModel;
using TPS_Sapt_8.TestData;

namespace MagentoTest
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using System;
    using OpenQA.Selenium;
    using OpenQA.Selenium.Chrome;
    using OpenQA.Selenium.Support.UI;
    using SeleniumExtras.WaitHelpers;
    using System.Threading.Tasks;
    using System.Reflection.Emit;
    using System.Drawing;
    using System.Linq;
    using OpenQA.Selenium.Interactions;

    [TestClass]
    public class MagentoTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;
        private HomePage homePage;
        private TeaAndCoffee teaAndCoffee;
        private Sweets sweets;
        private ShoppingCart shoppingCart;

        [TestInitialize]
        public void SetUp()
        {
            driver = new ChromeDriver();
            loginPage = new LoginPage(driver);
            homePage = new HomePage(driver);
            teaAndCoffee = new TeaAndCoffee(driver);
            sweets = new Sweets(driver);
            shoppingCart = new ShoppingCart(driver);

            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://www.directacasa.ro/");
        }

        
        // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ Testul 1 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        [TestMethod]
        public void TestCreateAccount()
        {
            //spre inregistrare/logare
            homePage.ClickSignIn();

            //creare unui cont nou
            loginPage.CreateAccount();

            //delogare
            loginPage.LogOut();
        }
        
        
        // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ Testul 2 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        [TestMethod]
        public void TestLoginAccount()
        {
            //spre inregistrare/logare
            homePage.ClickSignIn();

            //logare in cont
            loginPage.SignInAccount(Resource1.email, Resource1.password);

            //delogare
            loginPage.LogOut();
        }
        
        // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ Testul 3 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        [TestMethod]
        public void TestCumparaturi()
        {   
            //spre inregistrare/logare
            homePage.ClickSignIn();

            //creare unui cont nou
            loginPage.CreateAccount();

            //spre produse
            driver.FindElement(By.Id("logo")).Click();
            
            //cumparaturi ceai
            homePage.ClickTeaAndCoffee();
            teaAndCoffee.ComandaCeai();
            Thread.Sleep(2000);

            driver.Navigate().Back();
            driver.Navigate().Back();
            driver.Navigate().Back();

            //cumparaturi dulciuri
            homePage.ClickSweets();
            sweets.ComandaDulciuri();
            Thread.Sleep(2000);

            driver.Navigate().Back();
            driver.Navigate().Back();
            driver.Navigate().Back();

            IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)driver;
            jsExecutor.ExecuteScript("window.scrollTo(0, 0);");

            //check-out
            shoppingCart.ClickShoppingCart();
            shoppingCart.Finish();
            Thread.Sleep(1000);
            driver.Navigate().Refresh();
        }
        
        [TestCleanup]
        public void Cleanup()
        {
            driver.Quit();
        }
    }
}
