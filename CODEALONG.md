# Code-along: Testning i .NET – Unit, Integration och Playwright

Gästföreläsning, 1,5 timme. Två grenar:

| Gren | Innehåll |
|---|---|
| `codealong/start` | Utgångsläget. Varje steg ligger färdigt men **bortkommenterat**: markera blocket och avkommentera (VS: `Ctrl+K, Ctrl+U` · Rider/VS Code: `Ctrl+/`). |
| `codealong/facit` | Allt aktiverat och grönt. Kom ikapp med `git checkout codealong/facit -- <fil>`. |

## Förberedelser (gör innan föreläsningen)

1. .NET 8 SDK **och** .NET 9 SDK, Git, en IDE (Visual Studio 2022, Rider eller VS Code + C# Dev Kit)
2. Docker Desktop – igång
3. PowerShell 7 (`pwsh`)
4. ```powershell
   git clone https://github.com/sorrz/TheEinherjarRegistry.git
   cd TheEinherjarRegistry
   git checkout codealong/start
   dotnet build
   dotnet test                                   # hämtar SQL Server-imagen (~1,6 GB) första gången
   pwsh WebAppPlaywrightTesting/bin/Debug/net9.0/playwright.ps1 install chromium
   ```

## Steg 1 – Enhetstester (snabbt, ~7 min)

Fil: `InfrastruktureUnitTests/WarriorServiceTests.cs` och `WarriorHandlerTests.cs`

| Steg | Vad | Poäng |
|---|---|---|
| 1.1 | `CreateAsync_SavesWarrior_AndGivesItAnId` (aktivt) | Arrange – Act – Assert, EF Core InMemory |
| 1.2 | `UpdateAsync_ReturnsNull_WhenWarriorDoesNotExist` | Testa kantfallen, inte bara "happy path" |
| 1.3 | `[Theory]` + `[InlineData]` | Ett test, många indata |
| 1.4 | `InMemory_EmailSearch_IsCaseSensitive` | InMemory ≠ SQL Server (vi återkommer i 2.4) |
| 1.5 | `WarriorHandlerTests` med en handskriven fake | Testdubbletter: testa en klass utan dess beroenden |

```powershell
dotnet test InfrastruktureUnitTests
```

## Steg 2 – Integrationstester (fördjupning, ~22 min)

Filer: `WebPortalIntegrationTests/Infra/CustomWebApplicationFactory.cs`, `.../ServiceIntegrationTests.cs`, `WebPortalHttpTests.cs`

| Steg | Vad | Poäng |
|---|---|---|
| 2.0 | Gå igenom `CustomWebApplicationFactory` | Testcontainers (riktig SQL Server i Docker) + `WebApplicationFactory` (hela appen i minnet) + migreringar |
| 2.1 | Två första testerna (aktiva) – kör dem | Ett av dem kan bli **rött** beroende på körordning |
| 2.2 | Aktivera `IAsyncLifetime` (ta bort `/* */` på klassraden + metoderna) | Testisolering: töm tabellen före varje test |
| 2.3 | Rundresa (skriv i ett scope, läs i ett annat) + delete | Bevisa att det verkligen hamnade i databasen |
| 2.4 | `SqlServer_EmailSearch_IsCaseInsensitive` | Samma fråga som 1.4 – motsatt svar. Därför integrationstester. |
| 2.5 | `WebPortalHttpTests` | Hela vägen via HTTP: routing → Blazor → handler → EF → SQL |

```powershell
dotnet test WebPortalIntegrationTests
docker ps        # under körningen: se containrarna komma och gå
```

## Steg 3 – Playwright (fördjupning, ~25 min)

Starta appen i ett **eget** terminalfönster (SQL Server i Docker + WebPortal på http://localhost:5154):

```powershell
pwsh scripts/start-app.ps1
```

Filer: `WebAppPlaywrightTesting/WebAppPlaywrightTests.cs`, `BlazorPageTest.cs`

| Steg | Vad | Poäng |
|---|---|---|
| 3.1 | `Home_ShowsWelcomeHeading` (aktivt) | `Expect` väntar automatiskt – aldrig `Thread.Sleep` |
| 3.2 | Navigera via menyn | Lokalisera som en användare: `GetByRole`, inte CSS-sökvägar |
| 3.3a | Skapa krigare med `Page.GotoAsync` | **Flakigt!** Blazor Server är inte interaktivt förrän SignalR-kretsen är uppe |
| 3.3b | Byt till `GotoBlazorPageAsync` | Vänta på rätt signal (första RenderBatch över WebSocket) |
| 3.4–3.5 | Redigera / ta bort | Parallella tester: unika namn, rör aldrig andras data |
| 3.6 | Aktivera trace i `BlazorPageTest` | Felsök ett rött test i efterhand: `playwright.ps1 show-trace <zip>` |
| 3.7 | `playwright.ps1 codegen http://localhost:5154` | Spela in ett test – och städa upp det |

```powershell
dotnet test WebAppPlaywrightTesting
$env:HEADED = "1"; dotnet test WebAppPlaywrightTesting     # se webbläsaren
```

## Steg 4 – I pipelinen

`azure-pipelines.yml`: bygg → enhetstester → integrationstester (Docker finns på Microsofts Linux-agenter) → starta SQL + app → Playwright → spara traces vid fel. Exempelfil, inte körd mot en riktig Azure DevOps-organisation.

## Städa upp

```powershell
docker rm -f einherjar-sql
```
