using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;

namespace LoginAutomation
{
    public class LoginTests
    {
        public static IEnumerable<object[]> GetTestData()
        {
            using var reader = new StreamReader("LoginTestData.csv");
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture) { PrepareHeaderForMatch = a => a.Header.ToLower() });
            foreach (var record in csv.GetRecords<TestData>())
                yield return new object[] { record.Username, record.Password };
        }

        [Theory]
        [MemberData(nameof(GetTestData))]
        public void Login_WithValidCredentials_ShouldSucceed(string username, string password)
        {
            var options = new ChromeOptions();
            // Set HEADLESS=0 to watch the browser; headless by default so it also runs on CI.
            if (Environment.GetEnvironmentVariable("HEADLESS") != "0")
                options.AddArgument("--headless=new");

            using IWebDriver driver = new ChromeDriver(options);

            // login.html is copied next to the test assembly
            var path = Path.GetFullPath("login.html");
            driver.Navigate().GoToUrl(new Uri(path).AbsoluteUri);

            driver.FindElement(By.Id("username")).SendKeys(username);
            driver.FindElement(By.Id("password")).SendKeys(password);
            driver.FindElement(By.Id("loginButton")).Click();

            // The form has no server, so a GET submit reloads the page with the
            // credentials in the query string - that proves the form was filled and submitted.
            Thread.Sleep(1000);
            Assert.Contains($"username={username}", driver.Url);
            Assert.Contains($"password={password}", driver.Url);
        }

        public class TestData
        {
            public string Username { get; set; } = "";
            public string Password { get; set; } = "";
        }
    }
}

