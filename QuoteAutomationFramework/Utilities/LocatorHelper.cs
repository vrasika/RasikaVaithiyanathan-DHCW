using OpenQA.Selenium;

namespace QuoteAutomationFramework.Utilities
{
    public class LocatorHelper
    {
        // Reusable locators for main form
        public By InputByName(string name) =>
            By.XPath($"//input[@name='{name}']");

        public By ButtonByText(string text) =>
             By.XPath($"//button[normalize-space(text())='{text}']");

        public By CheckboxByText(string text) =>
        By.XPath($"//label[.//span[normalize-space(text())='{text}']]");

        // Submitted application reusable locators
        public By SubmittedFieldValue(string label) =>
            By.XPath($"//span[normalize-space(text())='{label}']/following::b[1]");

        public By SubmittedApplicationLegend() =>
            By.XPath("//legend[text()='Submitted Application']");

        public By ReturnButton() =>
            By.XPath("//button[text()='Return']");

        public By AttachmentInput => By.XPath("//input[@type='file']");

    }
}
