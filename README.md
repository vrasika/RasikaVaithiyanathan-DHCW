 📘Quote Automation Framework – UI Test Suite

**Author:** Rasika Vaithiyanathan
**Repository:** RasikaVaithiyanathan-DHCW

This repository contains the automated UI test suite for validating the **“Get a Quote”** web application.

The framework uses:

* C# (.NET 6)
* Reqnroll (Cucumber-style BDD)
* NUnit
* Selenium WebDriver
* Page Object Model (POM)
* CSV-driven test data
* Notepad-based application result logging
* Per-test execution logs (automation.log)

The complete suite is fully executable from the **command line**, as required.

---

## 🚀 1. Installation Requirements

### ✔ Install .NET 6 SDK

Download from:
[https://dotnet.microsoft.com/en-us/download/dotnet/6.0](https://dotnet.microsoft.com/en-us/download/dotnet/6.0)

Verify installation:

```bash
dotnet --version
```

### ✔ Install Google Chrome

Latest version recommended.

### ✔ Restore Dependencies

Run inside project folder:

```bash
dotnet restore
```

This installs Selenium, ChromeDriver, NUnit, Reqnroll, and all other dependencies.

---

## ▶️ 2. Run the Test Suite (Command Line)

Navigate to your project folder:

```bash
cd QuoteAutomationFramework
```

### ✔ Run all tests:

```bash
dotnet test
```

### ✔ Run tests by Tag:

```bash
dotnet test --filter "Category=Sanity"
dotnet test --filter "Category=Regression"
dotnet test --filter "Category=Submit"
```

Tag-based execution is handled via Reqnroll annotations in the feature files.

---

## 📄 3. Notepad Output (Submitted Application)

After submitting the form, the test suite collects all submitted values and stores them in:

```
TestData/SubmittedApplications.txt
```

Each record includes:

* Timestamp
* Username / Email
* First / Middle / Last Name
* Phone / Date of Birth
* Gender
* Car Make
* Address
* Communication preferences
* Privacy Policy acceptance
* Contact person info (iframe)
* Attachment file name

This text file grows with each run and provides full submission traceability.

---

## 🧪 4. Test Data (CSV Driven)

All test data is stored in:

```
TestData/TestData.csv
```

Scenario Outlines use:

```gherkin
And test data for "<scenarioType>" is loaded from CSV
```

Supported scenario types:

* `mandatory`
* `all`
* `partial`
* `empty`

This allows the framework to reuse the same steps while changing only data.

---

## 📝 5. Execution Logs (automation.log)

The framework generates detailed logs for every test run, stored at:

```
Logs/automation.log
```

Each log includes:

* Scenario begin & end
* Each step name executed
* Element interactions (click, send keys)
* Browser startup & shutdown
* Exceptions with stack trace
* Screenshot location (for failed scenarios)

Example snippet:

```
2025-11-25 02:12:04.233 [INFO] ===== Start Scenario: Submit with mandatory fields =====
2025-11-25 02:12:05.110 [DEBUG] Executing: Given the user is on the "Get a Quote" page
2025-11-25 02:12:09.551 [INFO] Entered 'testuser' into //input[@name='username']
2025-11-25 02:12:15.882 [ERROR] Scenario FAILED
2025-11-25 02:12:15.882 [INFO] Screenshot saved: Screenshots/20251125_021215_Submit_with_mandatory_fields.png
2025-11-25 02:12:15.883 [INFO] Driver disposed.
```

Logs help understand exactly what happened during the test run and simplify debugging.

---

## 📁 6. Project Structure

```
QuoteAutomationFramework
│
├── Drivers/
├── Pages/
├── Steps/
├── Hooks/
├── Utilities/
├── Features/
├── TestData/
│   ├── TestData.csv
│   └── SubmittedApplications.txt
│
├── Logs/
├── Screenshots/
├── appsettings.json
└
 ✔ 7. Submission Requirements (Checklist)

| Requirement                                          | Status      |
| ---------------------------------------------------- | ----------- |
| GitHub repo named **FirstnameLastname-DHCW**         | ✔ Completed |
| README includes dependency installation instructions | ✔ Included  |
| README includes command to run test suite            | ✔ Included  |
| README includes where results are stored             | ✔ Included  |
| Test suite runs via command line using `dotnet test` | ✔ Confirmed |
| Logging information documented                       | ✔ Included  |


