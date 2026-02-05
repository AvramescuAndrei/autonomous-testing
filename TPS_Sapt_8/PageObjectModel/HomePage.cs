using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace TPS_Sapt_8.PageObjectModel
{
    public class HomePage
    {
        private IWebDriver driver;

        public HomePage(IWebDriver browser)
        {
            driver = browser;
        }

        public void ClickSignIn()
        {
            //conditii
            driver.FindElement(By.Id("__gomagCookiePolicy")).Click();

            var elem = driver.FindElement(By.XPath("//a[@aria-label='Intra in cont']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", elem);
        }

        public void ClickTeaAndCoffee()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // astept sa imi gaseasca elementul cautat
            IWebElement element = wait.Until(driver =>
            {
                try
                {
                    var el = driver.FindElement(By.XPath("//div[@class='title' and normalize-space(text())='CEAI SI CAFEA']"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", el);
                    return el.Displayed ? el : null;
                }
                catch
                {
                    return null;
                }
            });
            // dau click pe element
            element.Click();
        }

        public void ClickSweets()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // astept sa imi gaseasca elementul cautat
            IWebElement element = wait.Until(driver =>
            {
                try
                {
                    var el = driver.FindElement(By.XPath("//div[@class='title' and normalize-space(text())='DULCIURI SI PATISERIE']"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", el);
                    return el.Displayed ? el : null;
                }
                catch
                {
                    return null;
                }
            });
            // dau click pe element
            element.Click();
        }
    }
}