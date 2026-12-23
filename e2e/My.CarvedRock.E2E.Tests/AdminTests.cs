using Bogus;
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
        await Page.GetByPlaceholder("Username").FillAsync("bob");
        await Page.GetByPlaceholder("Username").PressAsync("Tab");
        await Page.GetByPlaceholder("Password").FillAsync("bob");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "Create New" }).ClickAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).ClickAsync();
        await Expect(Page.Locator("form")).ToContainTextAsync("The Name field is required.");
    }

    [Test]
    public async Task CanSubmitNewproductsSucessfully()
    {
        await Page.GotoAsync("https://localhost:7224/Admin");
        await Page.GetByPlaceholder("Username").FillAsync("bob");
        await Page.GetByPlaceholder("Username").PressAsync("Tab");
        await Page.GetByPlaceholder("Password").FillAsync("bob");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "Create New" }).ClickAsync();
        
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
        await Page.GetByLabel("Name").ClickAsync();
        await Page.GetByLabel("Name").FillAsync(productToCreate.Name);
        await Page.GetByLabel("Category").ClickAsync();
        await Page.GetByLabel("Category").FillAsync(productToCreate.Category);
        await Page.GetByLabel("Price").ClickAsync();
        await Page.GetByLabel("Price").FillAsync($"{productToCreate.Price}");
        await Page.GetByLabel("Price").PressAsync("Tab");
        await Page.GetByLabel("Description").FillAsync(productToCreate.Description);
        await Page.GetByLabel("Description").PressAsync("Tab");
        await Page.GetByLabel("ImgUrl").FillAsync(productToCreate.ImgUrl);
        
        await Page.ScreenshotAsync(new() { Path = "screenshot-create-filled-in.png" });

        await Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).ClickAsync();
        
        await Page.ScreenshotAsync(new() { Path = "screenshot-new-admin-list.png" });
        
        await Expect(Page.Locator("tbody")).ToContainTextAsync(productToCreate.Name);
        await Expect(Page.Locator("tbody")).ToContainTextAsync(productToCreate.Description);
        await Expect(Page.Locator("tbody")).ToContainTextAsync(productToCreate.Category);
        await Expect(Page.Locator("tbody")).ToContainTextAsync($"{productToCreate.Price}");
        //BETTER:
        //await Expect(Page.Locator("tbody")).ToContainTextAsync($"{productToCreate.Price:F2}"):
        
        //ALSO BETTER: Find specific row for new product and validate the contents in that row
    }


    [Test]
    public async Task CanDeleteProduct()
    {
        await Page.GotoAsync("https://localhost:7224/Admin");
        await Page.GetByPlaceholder("Username").FillAsync("bob");
        await Page.GetByPlaceholder("Username").PressAsync("Tab");
        await Page.GetByPlaceholder("Password").FillAsync("bob");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();

        void PageDialogEventHandler(object? sender, IDialog dialog)
        {
            Console.WriteLine($"Dialog message: {dialog.Message}");
            dialog.DismissAsync();
            Page.Dialog -= PageDialogEventHandler;
        }
        Page.Dialog += PageDialogEventHandler;
        
        var deleteLink = Page.GetByTestId("Coastliner").GetByRole(AriaRole.Link, new() { Name = "Delete" });
        await deleteLink.ScreenshotAsync(new() { Path = "screenshot-delete-test.png" });
        await deleteLink.ClickAsync();

        await Expect(Page.GetByLabel("Confirm Delete")).ToContainTextAsync(new Regex("delete.*Coastliner"));
        
        await Page.GetByLabel("Confirm Delete").GetByText("Delete", new() { Exact = true }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Congratulations!" })).ToBeVisibleAsync();

        await Expect(Page.GetByRole(AriaRole.Paragraph)) .ToContainTextAsync("You have successfully (not really) deleted the product ID [2]");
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