using AutomationFrameworkDemo.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RestSharp;
using System.Net;

namespace AutomationFrameworkDemo.Tests
{

    [TestClass]
    public class APITests : BaseTest
    {
        [TestMethod]
        public void GetUsersAPI()
        {
            extentTest.Info("Sending GET request to /get");

            var client = new RestClient("https://httpbin.org");
            var request = new RestRequest("/get", Method.Get);
            request.AddHeader("Accept", "application/json");

            var response = client.Execute(request);

            extentTest.Info($"Status Code: {response.StatusCode}");
            extentTest.Info($"Response Body: {response.Content}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }
    }


}
