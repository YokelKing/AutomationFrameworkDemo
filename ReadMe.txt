🚀 Selenium C# Automation Framework (MSTest)

An enterprise-style UI & API automation framework built using Selenium, C#, MSTest, following Page Object Model (POM) principles.
Designed for scalability, reliability, and interview readiness.

📌 Key Features

✅ Selenium UI Automation (C#)
✅ API Automation (RestSharp)
✅ MSTest Test Framework
✅ Page Object Model (POM)
✅ Parallel Execution (Thread-safe WebDriver)
✅ Retry Mechanism (Enterprise-style, Action-based)
✅ Explicit & Custom Waits
✅ Excel Data-Driven Testing (EPPlus 8+)
✅ Extent Reports with Retry Visibility
✅ Clean separation of concerns
✅ GitHub-ready & CI-friendly structure

🧱 Framework Architecture

AutomationFrameworkDemo
│
├── Core
│   ├── BaseTest.cs
│   ├── DriverFactory.cs
│   ├── RetryLogic.cs
│   ├── ExtentReportManager.cs
│
├── Pages
│   ├── LoginPage.cs
│   ├── DashboardPage.cs
│
├── Tests
│   ├── UITests.cs
│   ├── APITests.cs
│
├── Utilities
│   ├── ExcelHelper.cs
│   ├── ExcelLicense.cs
│   ├── WaitHelper.cs
│   ├── ScreenshotHelper.cs
│
├── TestData
│   └── LoginData.xlsx
│
├── Reports          (ignored in Git)
├── Screenshots      (ignored in Git)
└── README.md

▶️ How to Run Tests
Prerequisites

.NET 8 SDK

Chrome browser

Visual Studio 2022+

Git

Steps

Clone the repo

Open solution in Visual Studio

Restore NuGet packages

Run tests via Test Explorer


🧪 Tools & Libraries Used

Selenium WebDriver

MSTest

RestSharp

EPPlus 8+

ExtentReports

Git & GitHub

👤 Author

Ashish Chauhan
Senior SDET | Automation Engineer