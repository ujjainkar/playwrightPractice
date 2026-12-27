using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Security.Cryptography.X509Certificates;

namespace PracticePlaywrightC
{
    public class PracticeTestsDay2
    {
        private IPlaywright playwright;

        [SetUp]
        public async Task Setup()
        {
            playwright = await Playwright.CreateAsync();
        }

        [Test]
        public async Task TestReporting()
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

            // Cature video
            await using var context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                RecordVideoDir = "report/videos/" + TestContext.CurrentContext.Test.Name + ".mp4",
                RecordVideoSize = new RecordVideoSize { Width = 1920, Height = 1080 },

            });

            // capture trace
            await context.Tracing.StartAsync(new TracingStartOptions
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });

            // Capture screenshot
            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "report/screenshots/"+TestContext.CurrentContext.Test.Name+".png",
                FullPage = true,
            });

           await context.Tracing.StopAsync(new TracingStopOptions
            {
                Path = "report/traces/" + TestContext.CurrentContext.Test.Name + ".zip"
            });

        }

        [Test]
        public async Task TestLinkAndStatus()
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

            // verify text present on screen
            var text = await page.Locator("#new-practice-title").TextContentAsync();
            Assert.That(text, Is.EqualTo("Practice Elements"));

        }

        [Test]
        public async Task TestCHeckboxAndRadioButtons()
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
            await page.GotoAsync("https://qaautomationlabs.com/testing/checkbox.php");

            // Checkbox operations
            await page.GetByTestId("checkbox-single").ClickAsync();
            await page.WaitForTimeoutAsync(5000);
            var checkboxStatus = await page.GetByTestId("checkbox-single").IsCheckedAsync();
            Assert.That(checkboxStatus, Is.True);
            var text = await page.GetByTestId("checkbox-message").TextContentAsync();
            Assert.That(text, Is.EqualTo("checked"));

            // Radio button operations
            await page.SetViewportSizeAsync(1920, 1080);
            await page.GotoAsync("https://qaautomationlabs.com/testing/radio-button.php");

            await page.GetByTestId("radio-gender-male").ClickAsync();
            await page.GetByTestId("radio-show-gender-btn").ClickAsync();
            var radioText = await page.GetByTestId("radio-result").TextContentAsync();
            Assert.That(radioText, Is.EqualTo("You selected: Male"));
        }

        [Test]
        public async Task TestWebTables()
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
            await page.GotoAsync("https://qaautomationlabs.com/testing/web-table.php");

            var tableRowCount = await page.GetByTestId("webtable-table").CountAsync();
            Console.WriteLine("Total rows in table: " + tableRowCount);
            await page.WaitForTimeoutAsync(5000);

        }

        [Test]
        public async Task TestShadowDOM()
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
            await page.GotoAsync("https://qaplayground.com/practice/shadow-dom");

            await page.GetByTestId("shadow-btn-basic").ClickAsync();
            
            var txt = await page.GetByTestId("result-s01").TextContentAsync();
            Assert.That(txt, Does.Contain("Shadow button clicked 1 time(s)"));
            await page.WaitForTimeoutAsync(5000);
        }
    }
}
