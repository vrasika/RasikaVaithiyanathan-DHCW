using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace QuoteAutomationFramework.Utilities
{
    public static class WebUtils
    {
        public static IWebElement WaitForElement(IWebDriver driver, By locator, int timeout = 10)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeout));
            return wait.Until(drv => drv.FindElement(locator));
        }

        public static void EnterText(IWebDriver driver, By locator, string value)
        {
            var element = WaitForElement(driver, locator);
            element.Clear();
            element.SendKeys(value);
            Logger.Debug($"Entered '{value}' into {locator}");
        }

        public static void Click(IWebDriver driver, By locator)
        {
            var element = WaitForElement(driver, locator);
            element.Click();
            Logger.Debug($"Clicked on {locator}");
        }
    }
}
