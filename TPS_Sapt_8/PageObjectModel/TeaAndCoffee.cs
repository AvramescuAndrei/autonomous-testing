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
    public class TeaAndCoffee
    {
        private IWebDriver driver; 
        
        public TeaAndCoffee(IWebDriver browser)
        {
            driver = browser;
        }
        
        public IReadOnlyCollection<IWebElement> allLinks => driver.FindElements(By.TagName("a"));
        
        public void ComandaCeai()
        {
            //fac un vector cu toate elementele selectate de mai sus
            List<IWebElement> linkList = allLinks.ToList();

            //imi caut elementul care ma intereseaza pe mine din vector
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var ceaiVerde = linkList.FirstOrDefault(el => el.Text.Trim() == "Ceai Celmar Verde");

            if (ceaiVerde != null)
            {
                //dau scroll pana la elementul meu
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].scrollIntoView(true);", ceaiVerde);

                //astept pana pot apasa click pe el
                wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                wait.Until(ExpectedConditions.ElementToBeClickable(ceaiVerde));

                //click
                ceaiVerde.Click();
            }
            else
            {

            }
            //adaug cantitatea + il pun in cart
            var qtyInput = driver.FindElement(By.Id("quantity"));
            qtyInput.Clear(); 
            qtyInput.SendKeys("10");
            driver.FindElement(By.XPath("//a[contains(@class, 'add-2-cart')]")).Click();

            //apas pe X (apare o singura data dupa ce pui in shop prima data ceva)
            IWebElement btnX = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.XPath("//button[contains(@class, 'fancybox-close-small')]")));
            btnX.Click();

            //ma duc in cart ca sa pot face verificare daca elementul s-a pus in cart
            var elem = driver.FindElement(By.XPath("//a[@aria-label='Cos de cumparaturi']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", elem);
            Thread.Sleep(1000);
            
            //verificare
            VerificareTeaAndCoffee();
        }
        public void VerificareTeaAndCoffee()
        {
            IWebElement productLink = driver.FindElement(By.XPath("//a[@class='title' and contains(text(),'Ceai Celmar Verde')]"));
            Assert.AreEqual("Ceai Celmar Verde", productLink.Text);
        }
    }
}
