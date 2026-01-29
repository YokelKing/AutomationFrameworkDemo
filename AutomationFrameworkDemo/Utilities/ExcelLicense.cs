using OfficeOpenXml;

namespace AutomationFrameworkDemo.Utilities
{
    public static class ExcelLicense
    {
        static ExcelLicense()
        {
            // ✅ EPPlus 8+ correct API
            ExcelPackage.License.SetNonCommercialPersonal("Demo automation framework");
        }

        public static void Init()
        {
            // Ensures static constructor runs
        }
    }
}
