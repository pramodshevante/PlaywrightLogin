using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;

namespace LoginTests
{
    [TestFixture]
    public class LoginTests
    {
        private IPlaywright _playwright;
        private IBrowser _browser;
        private IPage _page;

        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            _page = await _browser.NewPageAsync();
        }

        [TearDown]
        public async Task TearDown()
        {
            if (_page != null)
            {
                await _page.CloseAsync();
            }
            if (_browser != null)
            {
                await _browser.CloseAsync();
            }
            if (_playwright != null)
            {
                _playwright.Dispose();
            }
        }

        [Test]
        public async Task NavigateToGoogle()
        {
            // Navigate to Google
            await _page.Goto("https://www.google.com");

            // Wait for 5 seconds (so you can see browser)
            await _page.WaitForTimeoutAsync(5000);

            // Assert page title contains Google
            Assert.That(_page.Url, Does.Contain("google.com"));
        }
    }
}