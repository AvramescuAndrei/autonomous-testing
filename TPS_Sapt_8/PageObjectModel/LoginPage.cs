using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace TPS_Sapt_8.PageObjectModel
{
    public class LoginPage
    {
        IWebDriver driver;

        public LoginPage(IWebDriver browser)
        {
            driver = browser;
        }

        public IWebElement txtEmail => driver.FindElement(By.Id("_loginEmail"));
        public IWebElement txtPassword => driver.FindElement(By.Id("_loginPassword"));
        public IWebElement btnRegister => driver.FindElement(By.Id("doRegister"));
        public IWebElement btnLogin => driver.FindElement(By.Id("doLogin"));

        //generam un string random pentru o infinitate de teste
        public static string GenerateRandomString(int length = 5)
        {
            const string chars = "abDAWCAcdefghCAWMijklmnoKFROFpqrstuvwxOWQEIRyzCNASJLA";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public void SignInAccount(string email, string password)
        {
            txtEmail.SendKeys(email);
            txtPassword.SendKeys(password);
            btnLogin.Click();

            //verificare
            VerificareLogin();
        }

        public void CreateAccount()
        {
            btnRegister.Click();

            string randomString = GenerateRandomString();
            string Nume = "Nume" + randomString;
            string Prenume = "Prenume" + randomString;
            string Email = Nume + Prenume + "@yahoo.com";
            string Parola = "Parola" + randomString;

            //email ( am facut primul element asa deoarece, uneori se intampla ca pagina cu datele personale
            //pentru inregistrare se incarca prea repede si trecea peste bucata aceasta de cod, lasand
            //totul necompletat
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement emailElement = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("__emailRegister")));
            emailElement.SendKeys(Email);
           
            //nume
            driver.FindElement(By.XPath("//input[@name='lastname']")).SendKeys(Nume);

            //prenume
            driver.FindElement(By.XPath("//input[@name='firstname']")).SendKeys(Prenume);

            //parola
            driver.FindElement(By.Id("__passwordRegister")).SendKeys(Parola);
            driver.FindElement(By.XPath("//input[@name='confirmPassword']")).SendKeys(Parola);

            //conditii
            driver.FindElement(By.XPath("//input[@type='checkbox']")).Click();

            //inregistrare
            btnRegister.Click();

            //verificare
            VerificareLogin();
        }
        public void LogOut()
        {
            //delogare dupa 5 secunde
            Thread.Sleep(5000);
            driver.FindElement(By.XPath("//a[@href='https://www.directacasa.ro/contul-meu?logout=1']")).Click();
        }

        public void VerificareLogin()
        {
            var messageNewAccount = driver.FindElement(By.XPath("//div[@class='title account']/h3")).Text;
            var expectedMessage = "Contul meu";
            Assert.AreEqual(expectedMessage, messageNewAccount);
        }
    }
}