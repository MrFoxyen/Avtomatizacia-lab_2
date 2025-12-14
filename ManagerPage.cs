using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace BankingProjectTests_lab_2_avtomatizacia
{
    public class ManagerPage
    {
        private readonly IWebDriver driver;
        private readonly By customersButton = By.XPath("//button[@ng-click='showCust()']");
        private readonly By customersTableRows = By.XPath("//table//tbody//tr");

        public ManagerPage(IWebDriver driver) => this.driver = driver;

        public void OpenCustomersTab()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement button = wait.Until(ExpectedConditions.ElementToBeClickable(customersButton));
            button.Click();
        }

        public void DeleteCustomer(string customerName)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(drv => drv.FindElements(customersTableRows).Count > 0);

            var rows = driver.FindElements(customersTableRows);
            foreach (var row in rows)
            {
                if (row.Text.Contains(customerName))
                {
                    // шукаємо кнопку Delete всередині конкретного рядка
                    var deleteButton = row.FindElement(By.XPath(".//button[text()='Delete']"));
                    deleteButton.Click();
                    break;
                }
            }
        }


        public bool IsCustomerDeleted(string customerName)
        {
            var rows = driver.FindElements(customersTableRows);
            foreach (var row in rows)
            {
                if (row.Text.Contains(customerName))
                    return false;
            }
            return true;
        }
    }
}
