using System.Collections.Generic;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using QuoteAutomationFramework.Pages;
using QuoteAutomationFramework.Utilities;

namespace QuoteAutomationFramework.StepDefinitions
{
    [Binding]
    public class CommonSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly IWebDriver _driver;
        private readonly QuotePage _quotePage;

        private Dictionary<string, string> Data
        {
            get => _scenarioContext.TryGetValue("TestData", out Dictionary<string, string> d) ? d : new();
            set => _scenarioContext["TestData"] = value;
        }

        public CommonSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _driver = (IWebDriver)_scenarioContext["WebDriver"];
            _quotePage = new QuotePage(_driver);
        }

        [Given(@"the user is on the ""Get a Quote"" page")]
        public void GivenTheUserIsOnTheGetAQuotePage()
        {
            _quotePage.Navigate();
            Assert.IsTrue(_quotePage.IsOnQuotePage(), "Not on Get a Quote page");
        }

        [Given(@"test data for ""(.*)"" is loaded from CSV")]
        public void GivenTestDataForScenarioTypeIsLoadedFromCsv(string scenarioType)
        {
            Data = CsvDataReader.GetRowByScenarioType(scenarioType);
        }

        [Given(@"user enters username, email, password and confirmPassword for ""(.*)""")]
        public void GivenUserEntersUsernameEmailPasswordAndConfirmPassword(string scenarioType)
        {
            var d = Data;
            _quotePage.EnterCredentials(
                d.GetValueOrDefault("username", ""),
                d.GetValueOrDefault("email", ""),
                d.GetValueOrDefault("password", ""),
                d.GetValueOrDefault("confirmPassword", ""));
        }

        [Given(@"clicks on Name and navigates to subscreen")]
        public void GivenClicksOnNameAndNavigatesToSubscreen()
        {
            _quotePage.OpenNamePopup();
        }

        [Given(@"enters subscreen names and clicks Save for ""(.*)""")]
        public void GivenEntersSubscreenNamesAndClicksSave(string scenarioType)
        {
            var d = Data;
            _quotePage.FillNamePopup(
                d.GetValueOrDefault("firstName", ""),
                d.GetValueOrDefault("middleName", ""),
                d.GetValueOrDefault("lastName", ""),
                save: true);
        }

        [Given(@"user fills phone number and date of birth for ""(.*)""")]
        public void GivenUserFillsPhoneNumberAndDateOfBirth(string scenarioType)
        {
            var d = Data;
            _quotePage.EnterPhoneAndDob(
                d.GetValueOrDefault("phone", ""),
                d.GetValueOrDefault("dateOfBirth", ""));
        }

        [Given(@"user selects Country of Origin")]
        public void GivenUserSelectsCountryOfOrigin()
        {
            _quotePage.SelectCountryOfOriginFirst();
        }

        // 🔥 UPDATED: dynamically selects gender & communication preference from CSV
        [Given(@"user selects gender and communication checkbox for ""(.*)""")]
        public void GivenUserSelectsGenderAndCommunicationCheckboxFor(string scenarioType)
        {
            var d = Data;

            // gender = "Female" (only for all)
            _quotePage.ClickCheckboxIfLabelPresent(d.GetValueOrDefault("gender", ""));

            // communication preference = "I allow to contact me..."
            _quotePage.ClickCheckboxIfLabelPresent(d.GetValueOrDefault("allowedToContact", ""));
        }

        // 🔥 UPDATED: only communication checkbox (used in some flows)
        [Given(@"user selects communication preference for ""(.*)""")]
        public void GivenUserSelectsCommunicationPreferenceFor(string scenarioType)
        {
            var d = Data;
            _quotePage.ClickCheckboxIfLabelPresent(d.GetValueOrDefault("allowedToContact", ""));
        }

        [Given(@"user enters address and selects car make for ""(.*)""")]
        public void GivenUserEntersAddressAndSelectsCarMakeFor(string scenarioType)
        {
            var d = Data;
            _quotePage.EnterAddress(d.GetValueOrDefault("address", ""));
            _quotePage.SelectCarMake(d.GetValueOrDefault("carMake", ""));
        }

        [Given(@"user fills additional information in iframe for ""(.*)""")]
        public void GivenUserFillsAdditionalInformationInIframeFor(string scenarioType)
        {
            var d = Data;
            _quotePage.FillAdditionalInfo(
                d.GetValueOrDefault("contactPersonName", ""),
                d.GetValueOrDefault("contactPersonPhone", ""));
        }

        [Given(@"user uploads attachment file for ""(.*)""")]
        public void WhenUserUploadsAttachmentFileFor(string scenarioType)
        {
            // Only needed for 'all' scenario; skip for mandatory/partial/empty
            if (!string.Equals(Data["scenarioType"], "all", StringComparison.OrdinalIgnoreCase))
                return;

            var relativePath = Data["attachmentFilePath"];   // from your CSV

            // Build absolute path from project root
            var absolutePath = PathUtils.ResolveProjectRelativePath(relativePath);

            _quotePage.UploadAttachment(absolutePath);
        }

         // UPDATED: accept privacy policy via label from CSV
          [Given(@"user accepts Privacy Policy based on ""(.*)"" data")]
          public void GivenUserAcceptsPrivacyPolicyBasedOnData(string scenarioType)
          {
              var d = Data;
              _quotePage.ClickCheckboxIfLabelPresent(d.GetValueOrDefault("acceptPrivacy", ""));

          }

       
        [When(@"the user clicks the ""(.*)"" button")]
        public void WhenTheUserClicksTheButton(string buttonName)
        {
            string scenarioType = Data["scenarioType"];  // already loaded in Given step
            _quotePage.ClickButton(buttonName, scenarioType);
        }


        [Then(@"the user should see ""(.*)""")]
        public void ThenTheUserShouldSee(string expectedPage)
        {
            if (expectedPage == "Submitted Application")
                Assert.IsTrue(_quotePage.IsOnSubmittedApplicationPage());

            if (expectedPage == "Get a Quote")
                Assert.IsTrue(_quotePage.IsOnGetAQuotePage());
        }
    }
}
