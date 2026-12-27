using Microsoft.Playwright;

namespace PracticePlaywrightC
{
    public class PracticeTestsDay3
    {
        private IPlaywright playwright;

        [SetUp]
        public async Task Setup()
        {
            playwright = await Playwright.CreateAsync();
        }

        [Test]
        public async Task TestMenu()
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
        }

        [Test]
        public async Task TestUploadFile()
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
            await page.GotoAsync("https://qaplayground.com/practice/file-upload");

            // upload file
            await page.GetByTestId("fu-single-input").ClickAsync();
            await page.WaitForTimeoutAsync(3000);

            await page.GetByRole(AriaRole.Button).SetInputFilesAsync("test.txt");
            await page.WaitForTimeoutAsync(5000);
        }

        [Test]
        public async Task TestIframeWithDropdown()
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
            await page.GotoAsync("https://qaplayground.com/practice/iframes");

            // select iframe
            var iframeElement = page.FrameLocator("iframe[title = 'Form Iframe']");
            
            // select preferred language from iframe
            //await page.GetByTestId("iframe-lang-select").SelectOptionAsync("C#");
            await iframeElement.GetByTestId("iframe-lang-select").SelectOptionAsync(new SelectOptionValue { Label = "C#" });
            //await iframeElement.GetByTestId("iframe-lang-select").SelectOptionAsync(new SelectOptionValue { Value = "csharp" });
            //await iframeElement.GetByTestId("iframe-lang-select").SelectOptionAsync(new SelectOptionValue { Index = 5 });

            // select checkbox
            await iframeElement.GetByTestId("iframe-agree-chk").ClickAsync();

            //Click Save Preferences
            await iframeElement.GetByTestId("iframe-save-btn").ClickAsync();
            await page.WaitForTimeoutAsync(3000);

            // Verify saved preferences message
            if(await page.GetByTestId("result-s02").IsVisibleAsync())
            {
                var txt = await page.GetByTestId("result-s02").TextContentAsync();
                Assert.That(txt, Does.Contain("Saved: csharp | agreed"));
            }
        }

        [Test]
        public async Task TestPopup()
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
            await page.GotoAsync("https://qaplayground.com/practice/iframes");

            // handle popup

        }

        [Test]
        public async Task TestMouseHoverWithdragDrop()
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
            await page.GotoAsync("https://rahulshettyacademy.com/AutomationPractice/");

            // mouse hover
            await page.Locator("#mousehover").HoverAsync();
            
            // Drag Drop
            await page.GotoAsync("https://qaplayground.com/practice/drag-drop");
            await page.GetByTestId("dd-item").DragToAsync(page.GetByTestId("dd-drop-zone"));
            await page.WaitForTimeoutAsync(3000);
            var result = await page.GetByTestId("result-s01").TextContentAsync();
            Console.WriteLine(result);
            Assert.That(result, Does.Contain("Item dropped into zone"));
        }
    }
}
