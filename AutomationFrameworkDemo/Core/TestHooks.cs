using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using AutomationFrameworkDemo.Utilities;



namespace AutomationFrameworkDemo.Core
{

    [TestClass]
    public class TestHooks
    {
        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            ExcelLicense.Init();          // ✅ REQUIRED
            ExtentReportManager.InitReport();
        }

        [AssemblyCleanup]
        public static void AssemblyCleanup()
        {
            ExtentReportManager.FlushReport();
        }
    }


}
