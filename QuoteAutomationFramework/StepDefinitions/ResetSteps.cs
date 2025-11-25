using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using QuoteAutomationFramework.Pages;

namespace QuoteAutomationFramework.StepDefinitions
{
    [Binding]
    public class ResetSteps
    {
        private readonly IWebDriver _driver;
        private readonly QuotePage _quotePage;

        public ResetSteps(ScenarioContext scenarioContext)
        {
            _driver = (IWebDriver)scenarioContext["WebDriver"];
            _quotePage = new QuotePage(_driver);
        }

       [Then(@"all entered data should be cleared and form returns to initial state")]
        public void ThenAllEnteredDataShouldBeClearedAndFormReturnsToInitialState()
        {
            Assert.IsTrue(_quotePage.AreMainFieldsEmpty(), "Fields not empty after reset");
            Assert.IsTrue(_quotePage.IsOnQuotePage(), "Not on Get a Quote page after reset");
        }

        [Then(@"the form should remain empty and no error is shown")]
        public void ThenTheFormShouldRemainEmptyAndNoErrorIsShown()
        {
            Assert.IsTrue(_quotePage.AreMainFieldsEmpty(), "Form not empty after reset");
            Assert.IsTrue(_quotePage.IsOnQuotePage(), "Not on Get a Quote page after reset");
        }
    }
}
