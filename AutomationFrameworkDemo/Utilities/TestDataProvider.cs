using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;


namespace AutomationFrameworkDemo.Utilities
{

    public class TestDataProvider
    {
        public static IEnumerable<object[]> LoginData()
        {
            var data = ExcelHelper.ReadExcel("LoginData.xlsx", "Login");

            foreach (var row in data)
            {
                yield return new object[]
                {
                row["TestCase"],
                row["Username"],
                row["Password"],
                row["ExpectedResult"]
                };
            }
        }
    }

}
