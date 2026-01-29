using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;
using System.IO;
using System.Threading;


namespace AutomationFrameworkDemo.Core
{

    

    public class ExtentReportManager
    {
        private static ExtentReports extent;
        private static ThreadLocal<ExtentTest> extentTest = new ThreadLocal<ExtentTest>();

        public static void InitReport()
        {
            if (extent != null) return;

            string reportDir = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Reports"
            );

            if (!Directory.Exists(reportDir))
                Directory.CreateDirectory(reportDir);

            string reportPath = Path.Combine(
                reportDir,
                $"AutomationReport_{DateTime.Now:yyyyMMdd_HHmmss}.html"
            );

            var reporter = new ExtentSparkReporter(reportPath);
            extent = new ExtentReports();
            extent.AttachReporter(reporter);
        }

        public static ExtentTest CreateTest(string testName)
        {
            var test = extent.CreateTest(testName);
            extentTest.Value = test;
            return test;
        }

        public static ExtentTest GetTest()
        {
            return extentTest.Value;
        }

        public static void FlushReport()
        {
            extent.Flush();
        }
    }


}
