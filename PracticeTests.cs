using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace PracticePlaywrightC
{
    public class PracticeTests
    {
        private IPlaywright playwright;

        [SetUp]
        public async Task Setup()
        {
            playwright = await Playwright.CreateAsync();
        }

        [Test]
        public async Task TestChrome()
        {
            //Browser 
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                Channel = "chrome"
            });

            // Page
            var page = await browser.NewPageAsync();

            await page.GotoAsync("https://www.google.com/");
            await page.SetViewportSizeAsync(1920,1080);
            await page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).FillAsync("Playwright");
            await page.WaitForTimeoutAsync(3000);
        }

        [Test]
        public async Task TestEdge()
        {            
            //Browser 
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                Channel = "msedge"
            });

            // Page
            var page = await browser.NewPageAsync();

            await page.GotoAsync("https://www.google.com/");
            await page.SetViewportSizeAsync(1920, 1080);
            await page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).FillAsync("Playwright");
            await page.WaitForTimeoutAsync(3000);
        }

        [Test]
        public async Task TestFirefox()
        {
            //Browser 
            await using var browser = await playwright.Firefox.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
            });

            // Page
            var page = await browser.NewPageAsync();

            await page.GotoAsync("https://www.google.com/");
            await page.SetViewportSizeAsync(1920, 1080);
            await page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).FillAsync("Playwright");
            await page.WaitForTimeoutAsync(3000);
        }

        [Test]
        public async Task TestNavigation()
        {
            //Browser 
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                Channel = "chrome"
            });

            // Page
            var page = await browser.NewPageAsync();

            await page.SetViewportSizeAsync(1920, 1080);
            await page.GotoAsync("https://qaplayground.com/");
            
            // Click links - Practice
            await page.Locator("//*[@id=\"nav\"]/div/ul/li[2]/a").ClickAsync();
            
            // Click links - Forms
            await page.GetByTestId("new-practice-card-input-fields").ClickAsync();

            // refresh page
            await page.ReloadAsync();
            Assert.That(page.Url, Is.EqualTo("https://qaplayground.com/practice"));

            // Navigate back
            await page.GoBackAsync();

            // Navigate forward
            await page.GoForwardAsync();
            Assert.That(page.Url, Is.EqualTo("https://qaplayground.com/practice"));
        }
    }
}
