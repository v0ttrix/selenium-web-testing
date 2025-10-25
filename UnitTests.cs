//jaden mardini
//19-10-2025

using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SeleniumtestingA2
{
    [TestClass]
    public class UnitTests
    {
        //globals
        //the question marks tell C# that these will be assigned later (non null after SetUp)
        private IWebDriver? driver;
        private WebDriverWait? wait;

        //main URLs for my XAMPP web app
        private const string BaseUrl = "https://localhost/register/index.html";
        private const string ViewUrl = "https://localhost/register/viewRegistration.html";

        //this runs before every single test method
        [TestInitialize]
        public void SetUp()
        {
            //spin up chrome in headless mode (no GUI) and allow localhost https cert
            var options = new ChromeOptions();
            options.AcceptInsecureCertificates = true;
            options.AddArgument("--headless=new");          //runs faster / no window
            options.AddArgument("--window-size=1280,800");

            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

            //start each test on index.html
            driver.Navigate().GoToUrl(BaseUrl);
        }

        // =====================================================================
        // this runs after each test to close browser properly
        // =====================================================================
        [TestCleanup]
        public void TearDown()
        {
            driver?.Quit(); // null-safe quit
        }

        //helper: fill the form with valid data but allow overrides
        private void FillValidForm(string province = "ON", int participants = 1, string day = "day1")
        {
            if (driver == null) throw new InvalidOperationException("WebDriver not initialized");

            // -------- ARRANGE -------------
            driver.FindElement(By.Id("firstName")).SendKeys("Jaden");
            driver.FindElement(By.Id("lastName")).SendKeys("Mardini");
            driver.FindElement(By.Id("address")).SendKeys("64 uni st s");
            driver.FindElement(By.Id("city")).SendKeys("kitchener");
            new SelectElement(driver.FindElement(By.Id("province"))).SelectByValue(province);
            driver.FindElement(By.Id("postalCode")).SendKeys("N2E 0G1");
            driver.FindElement(By.Id("phone")).SendKeys("519-222-2222");
            driver.FindElement(By.Id("email")).SendKeys("jaden@testing.com");
            driver.FindElement(By.Id("numberOfParticipants")).SendKeys(participants.ToString());
            new SelectElement(driver.FindElement(By.Id("daysRegistered"))).SelectByValue(day);
        }

        //helper: click register + wait for navigation
        private void SubmitAndWaitForViewPage()
        {
            if (driver == null || wait == null) throw new InvalidOperationException("Not initialized");
            driver.FindElement(By.Id("btnSubmit")).Click();
            wait.Until(d => d.Url.Contains("viewRegistration.html"));
        }

        //helper: read price value from disabled input on view page
        private decimal ReadDisplayedPrice()
        {
            if (driver == null) throw new InvalidOperationException("WebDriver not initialized");
            string? val = driver.FindElement(By.Id("price")).GetAttribute("value");
            var match = Regex.Match(val ?? string.Empty, @"([0-9]+(\.[0-9]+)?)");
            return match.Success ? decimal.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) : 0m;
        }

        //helper: base price per participant from requirements
        private int SpecBase(string day) => day switch
        {
            "day1" => 450,
            "day2" => 350,
            "both" => 750,
            _ => throw new ArgumentException("Unexpected day")
        };

        //helper: expected total with 10% discount if >5
        private decimal SpecExpected(string day, int p)
        {
            decimal total = SpecBase(day) * p;          //explicitly decimal
            if (p > 5) total *= 0.9m;
            return total;
        }

        //SECTION A | 12 PROVINCE TESTS
        [DataTestMethod]
        [DataRow("ON"), DataRow("NL"), DataRow("PE"), DataRow("NS"), DataRow("NB"),
         DataRow("QC"), DataRow("SK"), DataRow("AB"), DataRow("BC"), DataRow("YT"),
         DataRow("NT"), DataRow("NU")]
        public void Province_Navigates(string prov)
        {
            FillValidForm(province: prov);
            SubmitAndWaitForViewPage();
            Assert.AreEqual(ViewUrl, driver!.Url);
        }

        //SECTION B | 6 PARTICIPANT TESTS
        [DataTestMethod]
        [DataRow(1), DataRow(2), DataRow(3), DataRow(4), DataRow(5), DataRow(6)]
        public void Participants_Navigate(int n)
        {
            FillValidForm(participants: n);
            SubmitAndWaitForViewPage();
            Assert.AreEqual(ViewUrl, driver!.Url);
        }

        //SECTION C | PRICE CHECKS (9 TESTS)
        [DataTestMethod]
        [DataRow("day1", 1), DataRow("day1", 3), DataRow("day1", 6),
         DataRow("day2", 1), DataRow("day2", 3), DataRow("day2", 6),
         DataRow("both", 1), DataRow("both", 3), DataRow("both", 6)]
        public void Price_Checks(string day, int p)
        {
            FillValidForm(day: day, participants: p);
            SubmitAndWaitForViewPage();
            decimal expected = SpecExpected(day, p);
            decimal actual = ReadDisplayedPrice();
            Assert.AreEqual(expected, actual, $"Spec price mismatch for {day} x{p}");
        }

        //SECTION D | DISCOUNT CHECKS (3 TESTS)
        [DataTestMethod]
        [DataRow("day1"), DataRow("day2"), DataRow("both")]
        public void Discount_Applies_When_More_Than_Five(string day)
        {
            FillValidForm(day: day, participants: 6);
            SubmitAndWaitForViewPage();
            decimal expected = SpecExpected(day, 6);
            decimal actual = ReadDisplayedPrice();
            Assert.AreEqual(expected, actual, "10% discount expected.");
        }

        //SECTION E | LINK TESTS (3 TESTS)
        private void ToView()
        {
            FillValidForm();
            SubmitAndWaitForViewPage();
        }

        [TestMethod]
        public void Link_TheEvent_GoesHome()
        {
            ToView();
            driver!.FindElement(By.CssSelector(".navbar-brand")).Click();
            wait!.Until(d => d.Url.Contains("index.html"));
            Assert.IsTrue(driver.Url.Contains("index.html"));
        }

        [TestMethod]
        public void Link_Home_GoesHome()
        {
            ToView();
            driver!.FindElement(By.LinkText("Home")).Click();
            wait!.Until(d => d.Url.Contains("index.html"));
            Assert.IsTrue(driver.Url.Contains("index.html"));
        }

        [TestMethod]
        public void Link_ConestogaCollege_ShouldExist()
        {
            ToView();
            Assert.IsTrue(driver!.FindElements(By.PartialLinkText("Conestoga")).Count > 0,
                "Missing Conestoga College link per requirement.");
        }

        //Nigative Validation tests for fun, it was not asked as part of the assignment
        [TestMethod]
        public void Phone_WithParentheses_ShouldBeAccepted_ByRequirement()
        {
            if (driver == null || wait == null) throw new InvalidOperationException("Not initialized");

            //fill manually so we can type the parentheses version
            driver.FindElement(By.Id("firstName")).SendKeys("Jaden");
            driver.FindElement(By.Id("lastName")).SendKeys("Mardini");
            driver.FindElement(By.Id("address")).SendKeys("64 uni s st");
            driver.FindElement(By.Id("city")).SendKeys("kitchener");
            new SelectElement(driver.FindElement(By.Id("province"))).SelectByValue("ON");
            driver.FindElement(By.Id("postalCode")).SendKeys("N2E 0G1");
            driver.FindElement(By.Id("phone")).SendKeys("(519)222-2222");
            driver.FindElement(By.Id("email")).SendKeys("jaden@testing.com");
            driver.FindElement(By.Id("numberOfParticipants")).SendKeys("1");
            new SelectElement(driver.FindElement(By.Id("daysRegistered"))).SelectByValue("day1");

            driver.FindElement(By.Id("btnSubmit")).Click();

            bool reached = wait.Until(d => d.Url.Contains("viewRegistration.html"));
            Assert.IsTrue(reached, "Phone format with parentheses should be accepted but is not.");
        }

        [TestMethod]
        public void PostalCode_Lowercase_ShouldBeAccepted()
        {
            FillValidForm();
            driver!.FindElement(By.Id("postalCode")).Clear();
            driver.FindElement(By.Id("postalCode")).SendKeys("n2l 3g1");
            driver.FindElement(By.Id("btnSubmit")).Click();
            bool reached = wait!.Until(d => d.Url.Contains("viewRegistration.html"));
            Assert.IsTrue(reached, "Lowercase postal codes should pass validation but do not.");
        }

        [TestMethod]
        public void Phone_MissingDashes_ShouldFail()
        {
            FillValidForm();
            driver!.FindElement(By.Id("phone")).Clear();
            driver.FindElement(By.Id("phone")).SendKeys("5195551234");
            driver.FindElement(By.Id("btnSubmit")).Click();
            Assert.IsTrue(driver.Url.Contains("index.html"),
                "Plain 10-digit phone should be rejected (no dashes).");
        }
    }
}