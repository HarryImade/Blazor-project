using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace gamehub_tests
{
    [TestCategory("Playwright")]
    [TestClass]
    public class GameHubTests : PageTest
    {
        [TestMethod]
        public async Task HomepageLoadsSuccessfully()
        {
            Page.PageError += (_, error) =>
                Console.WriteLine("PAGE ERROR: " + error);

            Page.Console += (_, message) =>
                Console.WriteLine("BROWSER: " + message.Text);

            Page.RequestFailed += (_, request) =>
                Console.WriteLine("REQUEST FAILED: " + request.Url);

            await Page.GotoAsync("https://localhost:7049");

            await Page.WaitForTimeoutAsync(8000);
        }

        [TestMethod]
        public async Task GamesPageLoadsSuccessfully()
        {
            await Page.GotoAsync("https://localhost:7049/games");

            var heading = Page.GetByRole(
                Microsoft.Playwright.AriaRole.Heading,
                new() { Name = "Browse Games" }
            );

            await Expect(heading).ToBeVisibleAsync(
                new() { Timeout = 15000 }
            );
        }
    }
}
