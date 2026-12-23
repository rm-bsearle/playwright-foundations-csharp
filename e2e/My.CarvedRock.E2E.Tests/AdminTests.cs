using Bogus;
using Microsoft.Playwright;

namespace My.CarvedRock.E2E.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class AdminTests : PageTest
{
    private const string AuthenticationStateFilename = "authState.json";
    private IPage _page = null!;
    
    [SetUp]
    public async Task SetUp()
    {
        if (!File.Exists(AuthenticationStateFilename))
        {
            await LoginAsAnAdmin();
        }

        var browserContext = await Browser.NewContextAsync(new BrowserNewContextOptions
        {
            StorageStatePath = AuthenticationStateFilename,
        });
        _page = await browserContext.NewPageAsync();
    }

    [OneTimeTearDown] // done after all tests in this class
    public void OneTimeTearDown()
    {
        File.Delete(AuthenticationStateFilename);
    }
    
    [Test]
    public async Task AdminIsAvailableForBob()
    {
        // await LoginAsAnAdmin();
        await _page.GotoAsync("https://localhost:7224/");
        // await Page.GetByRole(AriaRole.Link, new() { Name = "Sign in" }).ClickAsync();
        // await Page.GetByPlaceholder("Username").FillAsync("bob");
        // await Page.GetByPlaceholder("Username").PressAsync("Tab");
        // await Page.GetByPlaceholder("Password").FillAsync("bob");
        // await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await Expect(_page.GetByRole(AriaRole.Link, new() { Name = "Admin" })).ToBeVisibleAsync();
        await _page.GetByRole(AriaRole.Link, new() { Name = "Admin" }).ClickAsync();
        await Expect(_page.GetByRole(AriaRole.Link, new() { Name = "Create New" })).ToBeVisibleAsync();
    }


    [Test]
    public async Task ValidationErrorsAppearOnEmptySubmission()
    {
        // await LoginAsAnAdmin();
        await _page.GotoAsync("https://localhost:7224/admin");
        // await Page.GetByPlaceholder("Username").FillAsync("bob");
        // await Page.GetByPlaceholder("Username").PressAsync("Tab");
        // await Page.GetByPlaceholder("Password").FillAsync("bob");
        // await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        
        await _page.GetByRole(AriaRole.Link, new() { Name = "Create New" }).ClickAsync();

        await _page.GetByRole(AriaRole.Button, new() { Name = "Create" }).ClickAsync();
        await Expect(_page.Locator("form")).ToContainTextAsync("The Name field is required.");
    }

    [Test]
    public async Task CanSubmitNewproductsSucessfully()
    {
        // await LoginAsAnAdmin();
        await _page.GotoAsync("https://localhost:7224/Admin");
        // await Page.GetByPlaceholder("Username").FillAsync("bob");
        // await Page.GetByPlaceholder("Username").PressAsync("Tab");
        // await Page.GetByPlaceholder("Password").FillAsync("bob");
        // await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        
        await _page.GetByRole(AriaRole.Link, new() { Name = "Create New" }).ClickAsync();
        
        // Creating new product now
        
        var categories = new List<string> { "boots", "equip", "kayak" };
        var priceRanges = new Dictionary<string, List<decimal>>
        {
            { "boots", [50, 300]  },
            { "kayak", [100, 500] },
            { "equip", [20, 150] },
        };
        var productFaker = new Faker<Product>()
            .RuleFor(p => p.Name, f => f.Commerce.Product())
            .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
            .RuleFor(p => p.Category, f => f.PickRandom(categories))
            .RuleFor(p => p.Price, (f, p) => double.Parse(f.Commerce.Price(priceRanges[p.Category][0], priceRanges[p.Category][1])))
            .RuleFor(p => p.ImgUrl, f => f.Image.PicsumUrl());
        var productToCreate = productFaker.Generate(); // (25); if you need to generate many
        
        // check for initial focus??
        await _page.GetByLabel("Name").ClickAsync();
        await _page.GetByLabel("Name").FillAsync(productToCreate.Name);
        await _page.GetByLabel("Category").ClickAsync();
        await _page.GetByLabel("Category").FillAsync(productToCreate.Category);
        await _page.GetByLabel("Price").ClickAsync();
        await _page.GetByLabel("Price").FillAsync($"{productToCreate.Price}");
        await _page.GetByLabel("Price").PressAsync("Tab");
        await _page.GetByLabel("Description").FillAsync(productToCreate.Description);
        await _page.GetByLabel("Description").PressAsync("Tab");
        await _page.GetByLabel("ImgUrl").FillAsync(productToCreate.ImgUrl);
        
        await _page.ScreenshotAsync(new() { Path = "screenshot-create-filled-in.png" });

        await _page.GetByRole(AriaRole.Button, new() { Name = "Create" }).ClickAsync();
        
        await _page.ScreenshotAsync(new() { Path = "screenshot-new-admin-list.png" });
        
        await Expect(_page.Locator("tbody")).ToContainTextAsync(productToCreate.Name);
        await Expect(_page.Locator("tbody")).ToContainTextAsync(productToCreate.Description);
        await Expect(_page.Locator("tbody")).ToContainTextAsync(productToCreate.Category);
        await Expect(_page.Locator("tbody")).ToContainTextAsync($"{productToCreate.Price}");
        //BETTER:
        //await Expect(_page.Locator("tbody")).ToContainTextAsync($"{productToCreate.Price:F2}"):
        
        //ALSO BETTER: Find specific row for new product and validate the contents in that row
    }


    [Test]
    public async Task CanDeleteProduct()
    {
        // await LoginAsAnAdmin();
        await _page.GotoAsync("https://localhost:7224/Admin");
        // await Page.GetByPlaceholder("Username").FillAsync("bob");
        // await Page.GetByPlaceholder("Username").PressAsync("Tab");
        // await Page.GetByPlaceholder("Password").FillAsync("bob");
        // await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();

        void PageDialogEventHandler(object? sender, IDialog dialog)
        {
            Console.WriteLine($"Dialog message: {dialog.Message}");
            dialog.DismissAsync();
            _page.Dialog -= PageDialogEventHandler;
        }
        _page.Dialog += PageDialogEventHandler;
        
        var deleteLink = _page.GetByTestId("Coastliner").GetByRole(AriaRole.Link, new() { Name = "Delete" });
        await deleteLink.ScreenshotAsync(new() { Path = "screenshot-delete-test.png" });
        await deleteLink.ClickAsync();

        await Expect(_page.GetByLabel("Confirm Delete")).ToContainTextAsync(new Regex("delete.*Coastliner"));
        
        await _page.GetByLabel("Confirm Delete").GetByText("Delete", new() { Exact = true }).ClickAsync();
        await Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "Congratulations!" })).ToBeVisibleAsync();

        await Expect(_page.GetByRole(AriaRole.Paragraph)) .ToContainTextAsync("You have successfully (not really) deleted the product ID [2]");
    }

    private async Task LoginAsAnAdmin()
    {
        await Page.GotoAsync("https://localhost:7224/");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Sign in" }).ClickAsync();
        await Page.GetByPlaceholder("Username").FillAsync("bob");
        await Page.GetByPlaceholder("Username").PressAsync("Tab");
        await Page.GetByPlaceholder("Password").FillAsync("bob");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        
        Console.WriteLine("Logged in as bob - an admin");
        
        // THIS LINE IS IMPORTANT!! -- you need to get BACK to the site in order to
        // create finish the login and create the cookie that will auth in the CR site.
        await Expect(Page.Locator("#navbarNav")).ToContainTextAsync("BobSmith@email.com");

        await Page.Context.StorageStateAsync(new() { Path = AuthenticationStateFilename });
    }
}

public record Product
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public double Price { get; set; }
    public string Category { get; set; } = null!;
    public string ImgUrl { get; set; } = null!;
}