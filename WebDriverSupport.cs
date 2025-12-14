using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace BankingProjectTests_lab_2_avtomatizacia
{
    public static class WebDriverSupport
    {
        public static IWebDriver Create()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            return new ChromeDriver(options);
        }
    }
}
