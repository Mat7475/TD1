using Microsoft.Playwright;
using NUnit.Framework;

namespace TD1Front.E2ETests;

[TestFixture]
public class ProduitPageTests : BaseTest
{
    [SetUp]
    public async Task NavigateToProduitPage()
    {
        await Page.GotoAsync("/");
        await WaitForLoadingToComplete();
    }

    [Test]
    public async Task Test01_PageLoadsSuccessfully()
    {
        await Expect(Page.Locator("h1")).ToContainTextAsync("Produits");
        await Expect(Page.Locator(".filters")).ToBeVisibleAsync();
        
        await Expect(Page.Locator("input[placeholder='Rechercher par nom...']")).ToBeVisibleAsync();
        await Expect(Page.Locator("select").First).ToBeVisibleAsync();
        await Expect(Page.Locator("button.btn-search")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Test02_ProductsListDisplaysCards()
    {
        await Page.WaitForSelectorAsync(".produits-grid", new() { Timeout = 5000 });

        var productCards = await Page.Locator(".produit-card").CountAsync();
        Assert.That(productCards, Is.GreaterThan(0), "Au moins un produit devrait être affiché");

        var firstCard = Page.Locator(".produit-card").First;
        await Expect(firstCard.Locator("img")).ToBeVisibleAsync();
        await Expect(firstCard.Locator("h3")).ToBeVisibleAsync();
        await Expect(firstCard.Locator("text=Marque :")).ToBeVisibleAsync();
        await Expect(firstCard.Locator("text=Type :")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Test03_SearchFilterByNameWorks()
    {
        var searchInput = Page.Locator("input[placeholder='Rechercher par nom...']");
        var searchButton = Page.Locator("button.btn-search");

        await Page.WaitForSelectorAsync(".produit-card h3");
        var firstProductName = await Page.Locator(".produit-card h3").First.TextContentAsync();

        await searchInput.FillAsync(firstProductName ?? "");
        await searchButton.ClickAsync();
        await WaitForLoadingToComplete();

        var visibleProducts = await Page.Locator(".produit-card").CountAsync();
        Assert.That(visibleProducts, Is.GreaterThanOrEqualTo(1), "Au moins le produit recherché devrait être visible");

        var displayedName = await Page.Locator(".produit-card h3").First.TextContentAsync();
        Assert.That(displayedName, Does.Contain(firstProductName!));
    }


    [Test]
    public async Task Test05_ProductModalOpensAndCloses()
    {
        await Page.WaitForSelectorAsync(".produit-card");
        var firstProduct = Page.Locator(".produit-card").First;
        var productName = await firstProduct.Locator("h3").TextContentAsync();

        await firstProduct.ClickAsync();
        await Page.WaitForSelectorAsync(".modal-overlay", new() { State = WaitForSelectorState.Visible });

        await Expect(Page.Locator(".modal-overlay")).ToBeVisibleAsync();
        await Expect(Page.Locator(".modal-content h2")).ToContainTextAsync(productName!);
        await Expect(Page.Locator(".modal-details")).ToBeVisibleAsync();
        await Expect(Page.Locator("text=Stock :")).ToBeVisibleAsync();
        
        await Expect(Page.Locator("button.btn-delete")).ToBeVisibleAsync();
        await Expect(Page.Locator("button.btn-cancel")).ToBeVisibleAsync();

        await Page.Locator("button.btn-cancel").ClickAsync();

        await Expect(Page.Locator(".modal-overlay")).Not.ToBeVisibleAsync();
    }

    [Test]
    public async Task Test06_FilterByTypeWorks()
    {
        var typeSelect = Page.Locator("select").Nth(1);
        var searchButton = Page.Locator("button.btn-search");

        await typeSelect.SelectOptionAsync(new SelectOptionValue { Index = 1 });
        var selectedType = await typeSelect.Locator("option:checked").TextContentAsync();

        await searchButton.ClickAsync();
        await WaitForLoadingToComplete();

        await Page.WaitForSelectorAsync(".produit-card");
        var products = Page.Locator(".produit-card");
        var count = await products.CountAsync();
        
        Assert.That(count, Is.GreaterThan(0), "Des produits devraient être affichés pour ce type");
    }

    [TearDown]
    public async Task TearDown()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            await TakeScreenshot($"ProduitPage_{TestContext.CurrentContext.Test.Name}_Failed");
        }
    }
}
