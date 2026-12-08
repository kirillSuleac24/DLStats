using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

namespace PlaywrightTests;

[TestClass]
public class ItemStatsTest : PageTest
{
    //Title check
    [TestMethod]
    public async Task HasTitle()
    {
        await Page.GotoAsync("http://localhost:5235/itemstats");
        await Expect(Page).ToHaveTitleAsync(new Regex("DeadLock Item Stats"));
    }

    //Rank filter check, when rank is applied, the URL should show the change
    [TestMethod]
    public async Task RankFilter()
    {
        await Page.GotoAsync("http://localhost:5235/itemstats");
        await Page.GetByRole(AriaRole.Combobox).SelectOptionAsync(new[] { "Brick" });
        await Page.GetByRole(AriaRole.Button, new() { Name = "Filter" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync("http://localhost:5235/itemstats?rank=Brick");
    }
}