using Newtonsoft.Json.Linq;
using System.IO;

namespace AutomationFrameworkDemo.Core
{
    public class ConfigReader
    {
        private static JObject config;

        static ConfigReader()
        {
            config = JObject.Parse(File.ReadAllText("Config/config.json"));
        }

        public static string Get(string key)
        {
            return config[key].ToString();
        }
    }

}