using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

namespace PlaywrightTests;

[TestClass]
public class HomePageTest : PageTest
{
    //Title check
    [TestMethod]
    public async Task HasTitle()
    {
        await Page.GotoAsync("http://localhost:5235/");
        await Expect(Page).ToHaveTitleAsync(new Regex("DeadLock Stats"));
    }

    //Home page button check, the item stat should bring you to item page and the hero win rate button should bring you to hero win rate page
    [TestMethod]
    public async Task HomePageButtons()
    {
        await Page.GotoAsync("http://localhost:5235/");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Go To Item Stats" }).ClickAsync();
        await Expect(Page).ToHaveTitleAsync(new Regex("DeadLock Item Stats"));
        await Page.GetByRole(AriaRole.Link, new() { Name = "Home" }).ClickAsync();
        await Expect(Page).ToHaveTitleAsync(new Regex("DeadLock Stats"));
        await Page.GetByRole(AriaRole.Link, new() { Name = "Go To Hero Win Rates" }).ClickAsync();
        await Expect(Page).ToHaveTitleAsync(new Regex("DeadLock Win Rates"));
    }
    
    //Nav bar button check, the item stat should bring you to item page and the hero win rate button should bring you to hero win rate page
    [TestMethod]
    public async Task NavBarButtons()
    {
        await Page.GotoAsync("http://localhost:5235/");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Item Stats", Exact = true }).ClickAsync();
        await Expect(Page).ToHaveTitleAsync(new Regex("DeadLock Item Stats"));
        await Page.GetByRole(AriaRole.Link, new() { Name = "Home" }).ClickAsync();
        await Expect(Page).ToHaveTitleAsync(new Regex("DeadLock Stats"));
        await Page.GetByRole(AriaRole.Link, new() { Name = "Win Rate", Exact = true }).ClickAsync();
        await Expect(Page).ToHaveTitleAsync(new Regex("DeadLock Win Rates"));
        await Page.GetByRole(AriaRole.Link).Filter(new() { HasTextRegex = new Regex("^$") }).ClickAsync();
        await Expect(Page).ToHaveTitleAsync(new Regex("Deadlock - City Never Sleeps"));
    }
}