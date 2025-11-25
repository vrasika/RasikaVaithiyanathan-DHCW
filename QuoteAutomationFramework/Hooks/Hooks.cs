using System;
using System.IO;
using OpenQA.Selenium;
using Reqnroll;
using Allure.Commons;
using QuoteAutomationFramework.Drivers;
using QuoteAutomationFramework.Utilities;

namespace QuoteAutomationFramework.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly ScenarioContext _scenarioContext;
        private IWebDriver _driver;

        public Hooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        // -----------------------------------------------------------
        // BEFORE SCENARIO
        // -----------------------------------------------------------
        [BeforeScenario]
        public void BeforeScenario()
        {
            Logger.Step($"===== START SCENARIO: {_scenarioContext.ScenarioInfo.Title} =====");

            _driver = WebDriverFactory.Create();
            _scenarioContext["WebDriver"] = _driver;
        }

        // -----------------------------------------------------------
        // BEFORE STEP
        // -----------------------------------------------------------
        [BeforeStep]
        public void BeforeStep()
        {
            Logger.Step($"Executing Step: {_scenarioContext.StepContext.StepInfo.Text}");
        }

        // -----------------------------------------------------------
        // AFTER SCENARIO (LOGS + SCREENSHOT + ALLURE)
        // -----------------------------------------------------------
        [AfterScenario]
        public void AfterScenario()
        {
            try
            {
                string scenarioTitle = _scenarioContext.ScenarioInfo.Title;

                // Determine test status
                var status = _scenarioContext.ScenarioExecutionStatus switch
                {
                    ScenarioExecutionStatus.OK => Status.passed,
                    ScenarioExecutionStatus.TestError => Status.failed,
                    _ => Status.skipped
                };

                // Screenshot only on failure
                string screenshotPath = null;
                if (status == Status.failed)
                {
                    Logger.Error($"Scenario FAILED: {scenarioTitle}", _scenarioContext.TestError);

                    screenshotPath = TakeScreenshot(scenarioTitle);

                    if (File.Exists(screenshotPath))
                    {
                        AllureLifecycle.Instance.AddAttachment(
                            "Failure Screenshot",
                            "image/png",
                            screenshotPath
                        );
                    }
                }
                else
                {
                    Logger.Step($"Scenario PASSED: {scenarioTitle}");
                }

                // Update allure test case status
                AllureLifecycle.Instance.UpdateTestCase(t =>
                {
                    t.status = status;
                    t.name = scenarioTitle;
                });
            }
            catch (Exception ex)
            {
                Logger.Error("ERROR in AfterScenario hook", ex);
            }
            finally
            {
                // Quit driver
                _driver?.Quit();
                _driver?.Dispose();
                Logger.Info("Driver disposed.");

                Logger.Step("===== END SCENARIO =====");
            }
        }

        // -----------------------------------------------------------
        // SCREENSHOT HANDLER
        // -----------------------------------------------------------
        private string TakeScreenshot(string scenarioTitle)
        {
            try
            {
                var ss = ((ITakesScreenshot)_driver).GetScreenshot();

                // Project root (NOT bin/Debug)
                var projectRoot = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)
                                           ?.Parent?.Parent?.Parent?.FullName
                                    ?? AppDomain.CurrentDomain.BaseDirectory;

                string folder = ConfigReader.GetValue("Screenshot:Directory") ?? "Screenshots";
                string screenshotDir = Path.Combine(projectRoot, folder);
                Directory.CreateDirectory(screenshotDir);

                string safeName = string.Join("_", scenarioTitle.Split(Path.GetInvalidFileNameChars()));
                string fileName = $"{DateTime.Now:yyyyMMdd_HHmmss}_{safeName}.png";
                string fullPath = Path.Combine(screenshotDir, fileName);

                ss.SaveAsFile(fullPath);

                Logger.Info($"Screenshot saved at: {fullPath}");

                return fullPath;
            }
            catch (Exception ex)
            {
                Logger.Error("Screenshot capture failed.", ex);
                return null;
            }
        }
    }
}