using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using QuoteAutomationFramework.Utilities;
using System.Drawing;

namespace QuoteAutomationFramework.Drivers
{
    public static class WebDriverFactory
    {
        public static IWebDriver Create()
        {
            var browser = (ConfigReader.GetValue("TestSettings:Browser") ?? "Chrome").ToLower();
            Logger.Info($"Creating WebDriver: {browser}");

            IWebDriver driver;

            switch (browser)
            {
                case "chrome":
                default:
                    driver = CreateChromeDriver();
                    break;
            }

            var implicitWait = int.Parse(ConfigReader.GetValue("TestSettings:ImplicitWaitSeconds") ?? "5");
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(implicitWait);

            // Avoid maximize issue in Chrome 142
            driver.Manage().Window.Size = new Size(1920, 1080);

            return driver;
        }

        private static IWebDriver CreateChromeDriver()
        {
            var options = new ChromeOptions();

            // recommended stability options
            options.AddArgument("--disable-gpu");
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-extensions");
            options.AddArgument("--disable-popup-blocking");

            // fixes Chrome 142 window/maximize crash
            options.AddArgument("--disable-features=CalculateNativeWinOcclusion");
            options.AddArgument("--disable-backgrounding-occluded-windows");
            options.AddArgument("--disable-renderer-backgrounding");
            options.AddArgument("--disable-background-timer-throttling");

            // improves stability & avoids automation extension issues
            options.AddExcludedArgument("enable-automation");

            return new ChromeDriver(options);
        }
    }
}
