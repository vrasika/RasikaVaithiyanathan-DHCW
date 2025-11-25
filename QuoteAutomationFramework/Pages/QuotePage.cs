using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using QuoteAutomationFramework.Utilities;
using Reqnroll;
using SeleniumExtras.WaitHelpers;
using System;
using System.IO;

namespace QuoteAutomationFramework.Pages
{
    public class QuotePage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly LocatorHelper _loc = new();
        private readonly string _baseUrl;

        public QuotePage(IWebDriver driver)
        {
            _driver = driver;
            var explicitWait = int.Parse(ConfigReader.GetValue("TestSettings:ExplicitWaitSeconds") ?? "10");
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(explicitWait));
            _baseUrl = ConfigReader.GetValue("TestSettings:BaseUrl") ?? "https://skryabin.com/market/quote.html";
        }

        public void Navigate()
        {
            Logger.Info($"Navigating to {_baseUrl}");
            _driver.Navigate().GoToUrl(_baseUrl);
            _wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//legend[text()='Get a Quote']")));
        }

        public bool IsOnQuotePage()
        {
            try { return _driver.FindElement(By.XPath("//legend[text()='Get a Quote']")).Displayed; }
            catch { return false; }
        }

        // username, email, password, confirm password
        public void EnterCredentials(string username, string email, string password, string confirmPassword)
        {
            var usernameInput = _driver.FindElement(_loc.InputByName("username"));
            usernameInput.Clear(); usernameInput.SendKeys(username);

            var emailInput = _driver.FindElement(_loc.InputByName("email"));
            emailInput.Clear(); emailInput.SendKeys(email);

            var passwordInput = _driver.FindElement(_loc.InputByName("password"));
            passwordInput.Clear(); passwordInput.SendKeys(password);

            var confirmInput = _driver.FindElement(_loc.InputByName("confirmPassword"));
            confirmInput.Clear(); confirmInput.SendKeys(confirmPassword);
        }

        // Name mini-popup
        public void OpenNamePopup()
        {
            _driver.FindElement(By.XPath("//div[@class='container-fluid']//div//input[@name='name']")).Click();
            _wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//span[text()='Name']")));
        }

        public void FillNamePopup(string firstName, string middleName, string lastName, bool save)
        {
            _driver.FindElement(By.Id("firstName")).Clear();
            _driver.FindElement(By.Id("firstName")).SendKeys(firstName);

            _driver.FindElement(By.Id("middleName")).Clear();
            _driver.FindElement(By.Id("middleName")).SendKeys(middleName);

            _driver.FindElement(By.Id("lastName")).Clear();
            _driver.FindElement(By.Id("lastName")).SendKeys(lastName);

            var action = save ? "Save" : "Cancel";
            _driver.FindElement(By.XPath($"//span[text()='{action}']")).Click();

            _wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//legend[text()='Get a Quote']")));
        }

        // phone & DOB
        public void EnterPhoneAndDob(string phone, string dateOfBirth)
        {
            if (!string.IsNullOrWhiteSpace(phone))
            {
                var phoneInput = _driver.FindElement(By.XPath("//div[@class='container-fluid']//div//input[@name='phone']"));
                phoneInput.Clear(); phoneInput.SendKeys(phone);
            }

            if (!string.IsNullOrWhiteSpace(dateOfBirth))
            {
                var dobInput = _driver.FindElement(By.XPath("//div[@class='container-fluid']//div//input[@name='dateOfBirth']"));
                dobInput.Clear(); dobInput.SendKeys(dateOfBirth);
            }
        }

        // country of origin – first real value
        public void SelectCountryOfOriginFirst()
        {
            var select = new SelectElement(_driver.FindElement(By.Name("countryOfOrigin")));
            if (select.Options.Count > 1)
                select.SelectByIndex(1); // skip "Please Select..."
        }
        // address & car make
        public void EnterAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address)) return;
            var addressTextArea = _driver.FindElement(By.XPath("//textarea[@name='address']"));
            addressTextArea.Clear(); addressTextArea.SendKeys(address);
        }

        public void SelectCarMake(string carMake)
        {
            if (string.IsNullOrWhiteSpace(carMake)) return;
            var option = _driver.FindElement(By.XPath($"//select[@name='carMake']/option[@value='{carMake}']"));
            option.Click();
        }

        // iframe additional info + 3rd party agreement
        public void FillAdditionalInfo(string contactPersonName, string contactPersonPhone)
        {
            _driver.SwitchTo().Frame("additionalInfo");

            if (!string.IsNullOrWhiteSpace(contactPersonName))
            {
                var contactName = _driver.FindElement(By.XPath("//input[@name='contactPersonName']"));
                contactName.Clear(); contactName.SendKeys(contactPersonName);
            }

            if (!string.IsNullOrWhiteSpace(contactPersonPhone))
            {
                var contactPhone = _driver.FindElement(By.XPath("//input[@name='contactPersonPhone']"));
                contactPhone.Clear(); contactPhone.SendKeys(contactPersonPhone);
            }

            _driver.SwitchTo().DefaultContent();
        }

        // file upload
        public void UploadAttachment(string absoluteFilePath)
        {
            var fileInput = _driver.FindElement(_loc.AttachmentInput); // e.g. By.XPath("//input[@type='file']")
            fileInput.SendKeys(absoluteFilePath);
            Logger.Info($"Uploaded attachment: {absoluteFilePath}");
        }

        public void ClickCheckboxByLabel(string label)
        {
            _driver.FindElement(_loc.CheckboxByText(label)).Click();
            Logger.Info($"Clicked checkbox: {label}");
        }

        public void ClickCheckboxIfLabelPresent(string? label)
        {
            if (!string.IsNullOrWhiteSpace(label))
            {
                ClickCheckboxByLabel(label.Trim());
            }
        }


        public void ClickButton(string buttonText, string scenarioType)
        {
            _driver.FindElement(_loc.ButtonByText(buttonText)).Click();
            Logger.Info($"Clicked button: {buttonText}");

            // ----- Page validation AFTER clicking Submit -----
            if (buttonText.Equals("Submit", StringComparison.OrdinalIgnoreCase))
            {
                if (scenarioType.Equals("empty", StringComparison.OrdinalIgnoreCase))
                {
                    // User stays on Get a Quote page
                    _wait.Until(ExpectedConditions.ElementIsVisible(
                        By.XPath("//legend[text()='Get a Quote']")));
                }
                else
                {
                    // All other scenarios → Submitted Application page
                    _wait.Until(ExpectedConditions.ElementIsVisible(
                        By.XPath("//legend[text()='Submitted Application']")));
                }

                return;
            }

            // ----- For Refresh or Reset -----
            if (buttonText.Equals("Refresh", StringComparison.OrdinalIgnoreCase) ||
                buttonText.Equals("Reset", StringComparison.OrdinalIgnoreCase))
            {
                _wait.Until(ExpectedConditions.ElementIsVisible(
                    By.XPath("//legend[text()='Get a Quote']")));
            }
        }

        public bool IsOnSubmittedApplicationPage() =>
            _driver.FindElement(By.XPath("//legend[text()='Submitted Application']")).Displayed;

        public bool IsOnGetAQuotePage() =>
            _driver.FindElement(By.XPath("//legend[text()='Get a Quote']")).Displayed;

        public bool AreMainFieldsEmpty()
        {
            string username = _driver.FindElement(_loc.InputByName("username")).GetAttribute("value");
            string email = _driver.FindElement(_loc.InputByName("email")).GetAttribute("value");
            string password = _driver.FindElement(_loc.InputByName("password")).GetAttribute("value");
            string confirmPassword = _driver.FindElement(_loc.InputByName("confirmPassword")).GetAttribute("value");

            return string.IsNullOrWhiteSpace(username) &&
                   string.IsNullOrWhiteSpace(email) &&
                   string.IsNullOrWhiteSpace(password) &&
                   string.IsNullOrWhiteSpace(confirmPassword);
        }
    }
}
