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

        await Expect(Page.GetByText("GET A GRIP")).ToBeVisibleAsync();
        
    }
}