using Microsoft.Playwright;

namespace WebAppPlaywrightTesting;

// ============================================================================
// STEG 3 – PLAYWRIGHT: end-to-end-tester i en riktig webbläsare
// ----------------------------------------------------------------------------
// Förberedelse (en gång):  pwsh bin/Debug/net9.0/playwright.ps1 install chromium
// Starta appen:            pwsh scripts/start-app.ps1        (eget terminalfönster)
// Kör:                     dotnet test WebAppPlaywrightTesting
// Spela in ett test:       pwsh bin/Debug/net9.0/playwright.ps1 codegen http://localhost:5154
//
// Testerna körs PARALLELLT (MSTestSettings.cs). Därför skapar varje test sin
// egen krigare med ett unikt namn och rör aldrig någon annans data.
// ============================================================================
[TestClass]
public class WebAppPlaywrightTests : BlazorPageTest
{
    private static string UniqueName(string prefix) => $"{prefix} {Guid.NewGuid():N}"[..(prefix.Length + 9)];

    // Lokaliserare som återanvänds. Fälten saknar <label for=...>, därför name-attributet
    // (GetByLabel hade varit bättre – och bättre tillgänglighet. Se bilderna!)
    private ILocator NameField => Page.Locator("input[name='warrior.Name']");
    private ILocator EmailField => Page.Locator("input[name='warrior.Email']");
    private ILocator PhoneField => Page.Locator("input[name='warrior.PhoneNumber']");
    private ILocator CardFor(string name) => Page.Locator(".warrior-card").Filter(new() { HasText = name });

    // ---- 3.1 Första testet: öppna sidan och kontrollera rubriken -------------
    [TestMethod]
    public async Task Home_ShowsWelcomeHeading()
    {
        await Page.GotoAsync("/");

        await Expect(Page).ToHaveTitleAsync("Home");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Welcome to the Einherjar Registry" }))
            .ToBeVisibleAsync();   // Expect väntar automatiskt (upp till 5 s) – ingen Thread.Sleep!
    }

    // ---- 3.2 Navigera som en användare ---------------------------------------
    // [TestMethod]
    // public async Task NavMenu_TakesUserToWarriorList()
    // {
        // await Page.GotoAsync("/");

        // await Page.GetByRole(AriaRole.Link, new() { Name = "Warriors" }).ClickAsync();

        // await Expect(Page).ToHaveURLAsync(new Regex("/warriors$", RegexOptions.IgnoreCase));
        // await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Warriors of Valhalla" })).ToBeVisibleAsync();
        // await Expect(Page.Locator(".warrior-card").First).ToBeVisibleAsync();   // seed-datan finns
    // }

    // // ---- 3.3 Skapa en krigare (hela flödet) ----------------------------------
    // [TestMethod]
    // public async Task CreateWarrior_ShowsNewWarriorInList()
    // {
        // var name = UniqueName("Freja");

        // await Page.GotoAsync("/warriors");               // 3.3a: kör först så här. Flakigt! Varför?
        // // await GotoBlazorPageAsync("/warriors");      // 3.3b: ...byt sedan till den här
        // await Page.GetByRole(AriaRole.Button, new() { Name = "+ Add Warrior" }).ClickAsync();

        // await Expect(Page).ToHaveURLAsync(new Regex("/createwarrior$", RegexOptions.IgnoreCase));
        // await NameField.FillAsync(name);
        // await EmailField.FillAsync("freja@valhalla.se");
        // await PhoneField.FillAsync("070-000 00 00");
        // await Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).ClickAsync();

        // await Expect(Page).ToHaveURLAsync(new Regex("/warriors$", RegexOptions.IgnoreCase));
        // await Expect(CardFor(name)).ToBeVisibleAsync();
        // await Expect(CardFor(name)).ToContainTextAsync("freja@valhalla.se");
    // }

    // // ---- 3.4 Redigera --------------------------------------------------------
    // [TestMethod]
    // public async Task EditWarrior_SavesNewName()
    // {
        // var name = await CreateWarriorViaUiAsync("Tor");
        // var newName = UniqueName("Tor Åskgud");

        // await CardFor(name).GetByRole(AriaRole.Button, new() { Name = "Edit" }).ClickAsync();
        // await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = $"Edit {name}" })).ToBeVisibleAsync();
        // await NameField.FillAsync(newName);
        // await Page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();

        // await Expect(CardFor(newName)).ToBeVisibleAsync();
        // await Expect(CardFor(name)).ToHaveCountAsync(0);
    // }

    // // ---- 3.5 Ta bort ---------------------------------------------------------
    // [TestMethod]
    // public async Task DeleteWarrior_RemovesItFromList()
    // {
        // var name = await CreateWarriorViaUiAsync("Loke");

        // await CardFor(name).GetByRole(AriaRole.Button, new() { Name = "Delete" }).ClickAsync();

        // await Expect(CardFor(name)).ToHaveCountAsync(0);
    // }

    // // Hjälpmetod: Arrange-steget för 3.4 och 3.5. Returnerar det unika namnet.
    // private async Task<string> CreateWarriorViaUiAsync(string prefix)
    // {
        // var name = UniqueName(prefix);
        // await GotoBlazorPageAsync("/createwarrior");
        // await NameField.FillAsync(name);
        // await EmailField.FillAsync($"{prefix.ToLowerInvariant()}@valhalla.se");
        // await PhoneField.FillAsync("070-111 11 11");
        // await Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).ClickAsync();
        // await Expect(CardFor(name)).ToBeVisibleAsync();
        // return name;
    // }
}
