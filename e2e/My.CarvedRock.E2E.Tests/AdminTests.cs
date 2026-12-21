using Microsoft.Playwright;

namespace My.CarvedRock.E2E.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class AdminTests : PageTest
{
    [Test]
    public async Task AdminIsAvailableForBob()
    {
        await Page.GotoAsync("https://localhost:7224/");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Sign in" }).ClickAsync();
        await Page.GetByPlaceholder("Username").FillAsync("bob");
        await Page.GetByPlaceholder("Username").PressAsync("Tab");
        await Page.GetByPlaceholder("Password").FillAsync("bob");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Admin" })).ToBeVisibleAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "Admin" }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Create New" })).ToBeVisibleAsync();
    }


    [Test]
    public async Task ValidationErrorsAppearOnEmptySubmission()
    {
        await Page.GotoAsync("https://localhost:7224/admin");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Sign in" }).ClickAsync();
        await Page.GetByPlaceholder("Username").FillAsync("bob");
        await Page.GetByPlaceholder("Username").PressAsync("Tab");
        await Page.GetByPlaceholder("Password").FillAsync("bob");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "Create New" }).ClickAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).ClickAsync();
        await Expect(Page.Locator("form")).ToContainTextAsync("The Name field is required.");
    }

}