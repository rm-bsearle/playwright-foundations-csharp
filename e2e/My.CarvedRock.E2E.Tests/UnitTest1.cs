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

    [TestCaseSource(nameof(Users))]
    public async Task AddItemsToCartAndVerifyContents(User user)
    {
        await Page.GotoAsync("https://localhost:7224/Listing?cat=boots");
        var btn2 = Page.Locator("#add-btn-2");
        await btn2.ClickAsync();
        await btn2.ClickAsync();
        
        await Page.GetByTestId("Woodsman").GetByRole(AriaRole.Button, new() { Name = "Add to Cart" }).ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "Kayaks" }).ClickAsync();
        await Page.GetByTestId("Glide").GetByRole(AriaRole.Button, new() { Name = "Add to Cart" }).ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { NameString = "Cart" }).ClickAsync();
        // await Page.GetByPlaceholder("Username").FillAsync("bob");
        // await Page.GetByPlaceholder("Username").PressAsync("Tab");
        var usernameField = Page.GetByPlaceholder("Username");
        await usernameField.FillAsync(user.Username);
        await usernameField.PressAsync("Tab");
        
        // await Page.GetByPlaceholder("Password").PressAsync("Tab");
        // await Page.GetByLabel("Remember My Login").PressAsync("Tab");
        var passwordField = Page.GetByPlaceholder("Password");
        await passwordField.FillAsync(user.Password);
        await passwordField.PressAsync("Tab");
        
        await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        
        // await Expect(Page.Locator("tbody")).ToContainTextAsync("1");

        var table = Page.Locator("table");
        var coastlinerRow = table.Locator("tr").Filter(new() { HasText = "Coastliner" });
        await Expect(coastlinerRow).ToBeVisibleAsync();
        var quantityCell = coastlinerRow.Locator("td").Nth(3);
        await Expect(quantityCell).ToContainTextAsync("2");

         var tableRows = table.Locator("tr");
         await Expect(tableRows).ToHaveCountAsync(6); // three products plus grand total plus header plus buttons in footer
        
        await Expect(Page.Locator("#grand-total")).ToContainTextAsync("$564.96");
    }

    [Test]
    public async Task DelayedContentShowsUp()
    {
        await Page.GotoAsync("https://localhost:7224/");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Footwear" }).ClickAsync();
        await Expect(Page.Locator("#content-with-delay"))
            .ToContainTextAsync("This content was delayed by 2000 milliseconds",
                new LocatorAssertionsToContainTextOptions
                {
                    Timeout = 4_000,
                });
    }

    public static User[] Users =
    [
        new("bob", "bob"),
        new("alice", "alice"),
    ];

}
    public record User(string Username, string Password);
