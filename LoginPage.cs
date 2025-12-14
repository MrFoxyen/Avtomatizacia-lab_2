using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace BankingProjectTests_lab_2_avtomatizacia
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly By bankManagerLoginButton = By.XPath("//button[contains(text(),'Bank Manager Login')]");
        private readonly By customerSelect = By.CssSelector("select[ng-model='cust']");

        public LoginPage(IWebDriver driver) => this.driver = driver;

        private void SecondDelay() => Thread.Sleep(1000);

        public void Open()
        {
            driver.Navigate().GoToUrl("https://www.globalsqa.com/angularJs-protractor/BankingProject");
            SecondDelay();
        }

        public void LoginAsManager(int waitSeconds = 10)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(waitSeconds));

            // --- якщо користувач вже перейшов у Customer Login
            if (driver.FindElements(customerSelect).Count > 0)
            {
                throw new InvalidOperationException(
                    "❌ Користувач вручну натиснув 'Customer Login'. Тест зупинено."
                );
            }

            try
            {
                SecondDelay();
                var managerButton = wait.Until(ExpectedConditions.ElementToBeClickable(bankManagerLoginButton));
                managerButton.Click();
                SecondDelay();

                // --- після кліку перевіряємо: ми точно на Manager Dashboard?
                if (driver.FindElements(customerSelect).Count > 0)
                {
                    throw new InvalidOperationException(
                        "❌ Ви натиснули 'Customer Login' саме в момент, коли тест виконував логін менеджера."
                    );
                }
            }
            catch (WebDriverTimeoutException)
            {
                throw new InvalidOperationException("❌ Кнопка 'Bank Manager Login' не знайдена. Можливе втручання користувача");
            }
        }
    }
}
