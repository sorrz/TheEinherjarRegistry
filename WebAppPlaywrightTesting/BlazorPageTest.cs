using System.Text;
using Microsoft.Playwright;

namespace WebAppPlaywrightTesting;

// ============================================================================
// STEG 3 – PLAYWRIGHT: gemensam basklass för våra E2E-tester
// ----------------------------------------------------------------------------
// PageTest (från Microsoft.Playwright.MSTest) ger oss en ny webbläsarkontext
// och en ny Page per test – helt isolerade, som ett inkognitofönster.
//
// Appen måste vara igång:  pwsh scripts/start-app.ps1
// Annan adress?            $env:EINHERJAR_BASE_URL = "https://..."
// Se webbläsaren?          $env:HEADED = "1"
// ============================================================================
public abstract class BlazorPageTest : PageTest
{
    protected static string BaseUrl =>
        Environment.GetEnvironmentVariable("EINHERJAR_BASE_URL") ?? "http://localhost:5154";

    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = BaseUrl,                       // => Page.GotoAsync("/warriors") räcker
        ViewportSize = new() { Width = 1280, Height = 800 }
    };

    // ---- 3.3 Blazor Server-fällan ------------------------------------------
    // Sidan förrenderas på servern och SYNS direkt, men knapparna fungerar
    // först när SignalR-kretsen (WebSocket) är uppkopplad. Klickar testet för
    // tidigt händer ingenting -> flakigt test (8 av 10 körningar föll i vårt försök).
    // Lösning: vänta tills servern skickat sin första "RenderBatch" över WebSocket.
    protected async Task GotoBlazorPageAsync(string path)
    {
        var interactive = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        Page.WebSocket += (_, ws) => ws.FrameReceived += (_, frame) =>
        {
            var payload = frame.Text ?? (frame.Binary is null ? "" : Encoding.UTF8.GetString(frame.Binary));
            if (payload.Contains("JS.RenderBatch")) interactive.TrySetResult();
        };

        await Page.GotoAsync(path);
        await interactive.Task.WaitAsync(TimeSpan.FromSeconds(15));
    }

    // ---- 3.6 Trace: en "svart låda" för varje test ---------------------------
    // Spelar in skärmbilder, DOM, nätverk och konsol. Sparas bara när testet faller.
    // Öppna:  pwsh bin/Debug/net9.0/playwright.ps1 show-trace <fil>.zip
    // [TestInitialize]
    // public async Task StartTracingAsync()
    // {
        // await Context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true, Sources = true });
    // }

    // [TestCleanup]
    // public async Task StopTracingAsync()
    // {
        // var failed = TestContext.CurrentTestOutcome != UnitTestOutcome.Passed;
        // string? path = null;
        // if (failed)
        // {
            // path = Path.Combine(Environment.CurrentDirectory, "playwright-traces", $"{TestContext.TestName}.zip");
            // Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        // }

        // await Context.Tracing.StopAsync(new() { Path = path });
        // if (path is not null) TestContext.WriteLine($"Trace sparad: {path}");
    // }
}
