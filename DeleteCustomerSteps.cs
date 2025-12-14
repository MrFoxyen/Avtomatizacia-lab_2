using BankingProjectTests_lab_2_avtomatizacia;
using NUnit.Framework;
using OpenQA.Selenium;
using TechTalk.SpecFlow;
using System.Threading;

namespace BankingProjectTests_lab_2_avtomatizacia
{
    [Binding]
    public class DeleteCustomerSteps
    {
        private IWebDriver? driver;
        private LoginPage? loginPage;
        private ManagerPage? managerPage;

        // універсальна секундна пауза
        private void Pause() => Thread.Sleep(1000);

        [Given(@"I am on the login page")]
        public void GivenIAmOnTheLoginPage()
        {
            driver = WebDriverSupport.Create();
            loginPage = new LoginPage(driver);
            managerPage = new ManagerPage(driver);
            loginPage.Open();
            Pause();
        }

        [When(@"I login as a bank manager")]
        public void WhenILoginAsABankManager()
        {
            loginPage!.LoginAsManager();
            Pause();
        }

        [When(@"I open the Customers tab")]
        public void WhenIOpenTheCustomersTab()
        {
            managerPage!.OpenCustomersTab();
            Pause();
        }

        [When(@"I delete customer ""(.*)""")]
        public void WhenIDeleteCustomer(string customerName)
        {
            managerPage!.DeleteCustomer(customerName);
            Pause();
        }

        [Then(@"the customer ""(.*)"" should be removed from the list")]
        public void ThenCustomerShouldBeRemoved(string customerName)
        {
            Pause();
            Assert.That(managerPage!.IsCustomerDeleted(customerName), Is.True);
            driver!.Quit();
        }
    }
}
