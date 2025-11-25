using NUnit.Framework;
using OpenQA.Selenium;
using QuoteAutomationFramework.Pages;
using Reqnroll;

namespace QuoteAutomationFramework.StepDefinitions
{
    [Binding]
    public class RefreshSteps
    {
        private readonly IWebDriver _driver;
        private readonly QuotePage _quotePage;

        public RefreshSteps(ScenarioContext scenarioContext)
        {
            _driver = (IWebDriver)scenarioContext["WebDriver"];
            _quotePage = new QuotePage(_driver);
        }

        [Then(@"all entered data should be cleared and page reloads successfully")]
        public void ThenAllEnteredDataShouldBeClearedAndPageReloadsSuccessfully()
        {
            Assert.IsTrue(_quotePage.AreMainFieldsEmpty(), "Fields not empty after refresh");
            Assert.IsTrue(_quotePage.IsOnQuotePage(), "Not on Get a Quote page after refresh");
        }

        [Then(@"the form should remain empty and page reloads without error")]
        public void ThenTheFormShouldRemainEmptyAndPageReloadsWithoutError()
        {
            Assert.IsTrue(_quotePage.AreMainFieldsEmpty(), "Form not empty after refresh");
            Assert.IsTrue(_quotePage.IsOnQuotePage(), "Not on Get a Quote page after refresh");
        }
    }
}
