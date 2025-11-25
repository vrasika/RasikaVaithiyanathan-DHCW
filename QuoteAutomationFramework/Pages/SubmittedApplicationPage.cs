using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using QuoteAutomationFramework.Utilities;

namespace QuoteAutomationFramework.Pages
{
    public class SubmittedApplicationPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly LocatorHelper _loc = new();

        public SubmittedApplicationPage(IWebDriver driver)
        {
            _driver = driver;
            var explicitWait = int.Parse(ConfigReader.GetValue("TestSettings:ExplicitWaitSeconds") ?? "10");
            _wait = new WebDriverWait(_driver, System.TimeSpan.FromSeconds(explicitWait));
        }

        public bool IsDisplayed()
        {
            try
            {
                _wait.Until(ExpectedConditions.ElementIsVisible(_loc.SubmittedApplicationLegend()));
                return true;
            }
            catch { return false; }
        }

        private string GetFieldValue(string label)
        {
            try
            {
                var locator = By.XPath(
                    $"//span[normalize-space(text())='{label}']/following::b[1]"
                );

                var element = _driver.FindElements(locator).FirstOrDefault();
                return element?.Text.Trim() ?? "";
            }
            catch
            {
                return "";
            }
        }

        public Dictionary<string, string> GetSubmittedValues(string[] labels)
        {
            var dict = new Dictionary<string, string>();

            foreach (var label in labels)
            {
                string value = GetFieldValue(label);
                dict[label] = value == "" ? "N/A" : value;
            }

            return dict;
        }


        public bool IsReturnButtonVisible()
        {
            try
            {
                return _wait.Until(ExpectedConditions.ElementIsVisible(_loc.ReturnButton())).Displayed;
            }
            catch { return false; }
        }

        public void ClickReturn()
        {
            _driver.FindElement(_loc.ReturnButton()).Click();
            _wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//legend[text()='Get a Quote']")));
        }

        public List<string> GetAllFieldErrors()
        {
            var els = _driver.FindElements(
                By.XPath("//label[contains(@class,'error') and contains(text(),'This field is required')]")
            );

            return els.Select(e => e.Text.Trim()).ToList();
        }

    }
}
