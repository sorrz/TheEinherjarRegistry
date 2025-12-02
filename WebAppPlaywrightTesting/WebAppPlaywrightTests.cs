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

// pwsh bin/Debug/netX/playwright.ps1 install
// pwsh bin/Debug/netX/playwright.ps1 codegen demo.playwright.dev/todomvc



    
}