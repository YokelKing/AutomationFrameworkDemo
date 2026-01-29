using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationFrameworkDemo.Core
{
    public delegate void TestStep(string message);

    public class DelegateHelper
    {
        public static void ExecuteStep(TestStep step, string msg)
        {
            step(msg);
        }
    }
}
