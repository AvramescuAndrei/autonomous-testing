using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace TPS_Sapt_8.PageObjectModel
{
    public class ShoppingCart
    {
        private IWebDriver driver;
        
        public ShoppingCart(IWebDriver browser)
        {
            driver = browser;
        }
        
        public IWebElement finishShopping => driver.FindElement(By.XPath("//a[@href='https://www.directacasa.ro/finalizeaza-comanda' and @class='btn btn-cmd full fr -g-order-checkout-button']"));
        public IWebElement txtPhone => driver.FindElement(By.XPath("//input[@name='phone']"));
        public IWebElement txtAddress => driver.FindElement(By.XPath("//input[@name='shipping_address']"));
        public IWebElement txtZipcode => driver.FindElement(By.XPath("//input[@name='shipping_zipcode']"));
        public IWebElement checkBoxConditions => driver.FindElement(By.XPath("//input[@name='agreePersonalInformation']"));
        
        public void ClickShoppingCart()
        {
            var elem = driver.FindElement(By.XPath("//a[@aria-label='Cos de cumparaturi']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", elem);
        }

        public void Finish()
        {
            finishShopping.Click();

            txtPhone.SendKeys("0712345678");
            txtAddress.SendKeys("Strada Stefan cel Mare 16, Bloc B3, Et. 1, Ap. 8 ");
            txtZipcode.SendKeys("701943");
            checkBoxConditions.Click();
        }
    }
}
