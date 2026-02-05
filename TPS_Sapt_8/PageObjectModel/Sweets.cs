using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TPS_Sapt_8.PageObjectModel
{
    public class Sweets
    {
        private IWebDriver driver;
        
        public Sweets(IWebDriver browser)
        {
            driver = browser;
        }
        
        public IReadOnlyCollection<IWebElement> allLinks => driver.FindElements(By.TagName("a"));
        
        public void ComandaDulciuri()
        {
            //Aceasi logica de la ceai & cafea
            List<IWebElement> linkList = allLinks.ToList();

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var pufuleti = linkList.FirstOrDefault(el => el.Text.Trim() == "PUFULEȚI FAMILY PIZZA 10X150 G");

            if (pufuleti != null)
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].scrollIntoView(true);", pufuleti);

                wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                wait.Until(ExpectedConditions.ElementToBeClickable(pufuleti));

                pufuleti.Click();
            }
            else
            {

            }
            
            var qtyInput = driver.FindElement(By.Id("quantity"));
            qtyInput.Clear();
            qtyInput.SendKeys("2");
            driver.FindElement(By.XPath("//a[contains(@class, 'add-2-cart')]")).Click();
            Thread.Sleep(1000);

            var elem = driver.FindElement(By.XPath("//a[@aria-label='Cos de cumparaturi']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", elem);
            Thread.Sleep(1000);
            
            //verificare
            VerificareSweets();
        }

        public void VerificareSweets()
        {
            IWebElement productLink = driver.FindElement(By.XPath("//a[@class='title' and contains(text(),'PUFULEȚI FAMILY PIZZA 10X150 G')]"));
            Assert.AreEqual("PUFULEȚI FAMILY PIZZA 10X150 G", productLink.Text);
        }
    }
}
