using Microsoft.Playwright;

namespace My.CarvedRock.E2E.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class Tests : PageTest
{
    [Test]
    public async Task HomePageHasCorrectContent()
    {
        await Page.GotoAsync("https://localhost:7224");
        await Page.ScreenshotAsync(new () { Path = "screenshot.png" });

        // Expect a title "to contain" a substring.
        await Expect(Page).ToHaveTitleAsync("Carved Rock Fitness");

        var bannerTextLocator = Page.GetByText("GET A GRIP");
        await bannerTextLocator.ScreenshotAsync(new() { Path = "screenshot-banner.png" });

        await bannerTextLocator.HighlightAsync(); //troubleshooting - don't commit
        await Page.ScreenshotAsync(new() { Path = "screenshot-highlighted.png" });
        await Expect(Page.GetByText("GET A GRIP")).ToBeVisibleAsync();
    }

    [Test]
    public async Task CanAddItemsToCartOnFootwearPage()
    {
        await Page.GotoAsync("https://localhost:7224/");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Footwear" }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Cell, new() { Name = "Trailblazer Trailblazer" })).ToBeVisibleAsync();
        await Expect(Page.GetByAltText("Trailblazer")).ToBeVisibleAsync();

        var btn1 = Page.Locator("#add-btn-1");
        await Expect(btn1).ToBeVisibleAsync();
        await btn1.ClickAsync();
        
        await Expect(Page.Locator("#carvedrockcart")).ToContainTextAsync("Cart (1)");
    }
}