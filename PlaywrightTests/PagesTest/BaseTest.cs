using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace TD1Front.E2ETests;

/// <summary>
/// Classe de base pour tous les tests Playwright
/// </summary>
public class BaseTest : PageTest
{
    protected const string BaseUrl = "https://localhost:7031"; // Ajustez selon votre config
    protected const string ApiUrl = "http://localhost:5283/api";

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions()
        {
            BaseURL = BaseUrl,
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
            IgnoreHTTPSErrors = true,
        };
    }

    /// <summary>
    /// Attend que le loader disparaisse
    /// </summary>
    protected async Task WaitForLoadingToComplete()
    {
        await Page.WaitForSelectorAsync("text=Chargement...", new()
        {
            State = WaitForSelectorState.Hidden,
            Timeout = 10000
        });
    }

    /// <summary>
    /// Prend une capture d'écran avec un nom descriptif
    /// </summary>
    protected async Task TakeScreenshot(string name)
    {
        await Page.ScreenshotAsync(new()
        {
            Path = $"screenshots/{name}_{DateTime.Now:yyyyMMdd_HHmmss}.png",
            FullPage = true
        });
    }
}
