using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

namespace WebAppPlaywrightTesting;

[TestClass]
public class WebAppPlaywrightTests : PageTest
{
    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
  
        };
    }

    public async Task Test1()
    {
        Page.GotoAsync("https://google.com/");
        Task.Delay(1000);
    }

// pwsh bin/Debug/netX/playwright.ps1 install
// pwsh bin/Debug/netX/playwright.ps1 codegen demo.playwright.dev/todomvc


}