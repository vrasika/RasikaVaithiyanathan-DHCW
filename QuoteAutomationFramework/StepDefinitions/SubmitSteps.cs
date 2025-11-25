using System.Collections.Generic;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using QuoteAutomationFramework.Pages;
using QuoteAutomationFramework.Utilities;
using System.IO;


namespace QuoteAutomationFramework.StepDefinitions
{
    [Binding]
    public class SubmitSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly IWebDriver _driver;
        private readonly SubmittedApplicationPage _submittedPage;

        private Dictionary<string, string> Data
        {
            get => _scenarioContext.TryGetValue("TestData", out Dictionary<string, string> d) ? d : new();
            set => _scenarioContext["TestData"] = value;
        }
        private Dictionary<string, string> SubmittedValues
        {
            get => _scenarioContext.TryGetValue("SubmittedValues", out Dictionary<string, string> d) ? d : new();
            set => _scenarioContext["SubmittedValues"] = value;
        }

        public SubmitSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _driver = (IWebDriver)_scenarioContext["WebDriver"];
            _submittedPage = new SubmittedApplicationPage(_driver);
        }

        [Then(@"the submitted application page should be displayed")]
        public void ThenTheSubmittedApplicationPageShouldBeDisplayed()
        {
            Assert.IsTrue(_submittedPage.IsDisplayed(), "Submitted Application page not displayed");
        }


        [Then(@"the Return button should be visible and navigates back to Get a Quote when clicked")]
        public void ThenTheReturnButtonShouldBeVisibleAndNavigatesBackToGetAQuoteWhenClicked()
        {
            Assert.IsTrue(_submittedPage.IsReturnButtonVisible(), "Return button not visible");
            _submittedPage.ClickReturn();

            var quotePage = new QuotePage(_driver);
            Assert.IsTrue(quotePage.IsOnQuotePage(), "Not back on Get a Quote page after Return");
        }

        [Then(@"the submitted details should be stored in a notepad file")]
        public void ThenTheSubmittedDetailsShouldBeStoredInANotepadFile()
        {
            string scenarioType = Data["scenarioType"].ToLower();

            // Labels differ based on scenario type
            string[] labelsMandatory =
            {
        "Agreed To Privacy Policy",
         "Username",
        "Email",
        "Password",
        "First Name",
        "Last Name",
        "Name",
        "Location",
        "Current Date",
        "Current Time"
    };

            string[] labelsAll =
            {
        "Agreed To Privacy Policy",
        "Allowed To Contact",
        "Username",
        "Email",
        "Password",
        "First Name",
        "Last Name",
        "Name",
        "Location",
        "Current Date",
        "Current Time",
        "Phone",
        "Date Of Birth",
        "Country Of Origin",
        "Gender",
        "Address",
        "Car Make",
        "Contact Person Name",
        "Contact Person Phone",
        "Attachment Name"
    };

            // Choose correct label list
            var labels = scenarioType == "all"
                ? labelsAll
                : labelsMandatory;

            // Fetch values from page
            var submittedValues = _submittedPage.GetSubmittedValues(labels);

            // Save to notepad
            TextFileStore.AppendSubmittedApplication(submittedValues);
        }


        [Then(@"validation errors should be shown for missing mandatory fields")]
        public void ThenValidationErrorsShouldBeShownForMissingMandatoryFields()
        {
            var errors = _submittedPage.GetAllFieldErrors();

            // Expecting at least 4 errors (username, email, password, name)
            Assert.IsTrue(errors.Count >= 4,
                $"Expected at least 4 required-field errors, but found {errors.Count}");

            // All errors must match expected text
            Assert.IsTrue(errors.All(e => e == "This field is required."),
                "One or more error messages are incorrect.");
        }

    }
}
