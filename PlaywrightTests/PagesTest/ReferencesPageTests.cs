using Microsoft.Playwright;
using NUnit.Framework;

namespace TD1Front.E2ETests;

[TestFixture]
public class ReferencesPageTests : BaseTest
{
    [SetUp]
    public async Task NavigateToReferencesPage()
    {
        await Page.GotoAsync("/ref");
        await WaitForLoadingToComplete();
    }

    [Test]
    public async Task Test01_PageLoadsWithBothLists()
    {

        await Expect(Page.Locator("h1")).ToContainTextAsync("Gestion des Marques et Types");

        await Expect(Page.Locator("h2:has-text('Marques')")).ToBeVisibleAsync();
        await Expect(Page.Locator("h2:has-text('Types de Produits')")).ToBeVisibleAsync();

        await Expect(Page.Locator(".container-grid")).ToBeVisibleAsync();
        
        var listContainers = await Page.Locator(".list-container").CountAsync();
        Assert.That(listContainers, Is.EqualTo(2), "Il devrait y avoir deux conteneurs de liste");
    }

    [Test]
    public async Task Test05_DeleteModalShowsProductWarning()
    {
        await Page.WaitForSelectorAsync(".list-container .item-list li");
        
        var items = Page.Locator(".list-container").First.Locator(".item-list li");
        var itemCount = await items.CountAsync();
        
        bool foundItemWithProducts = false;
        
        for (int i = 0; i < itemCount; i++)
        {
            var itemText = await items.Nth(i).Locator("span").TextContentAsync();
            
            var match = System.Text.RegularExpressions.Regex.Match(itemText!, @"\((\d+) produits?\)");
            if (match.Success && int.Parse(match.Groups[1].Value) > 0)
            {
                await items.Nth(i).Locator("button.btn-delete").ClickAsync();
                await Page.WaitForSelectorAsync(".modal-overlay");
                
                await Expect(Page.Locator(".modal-warning-box")).ToBeVisibleAsync();
                await Expect(Page.Locator(".modal-warning-box")).ToContainTextAsync("produit");
                
                foundItemWithProducts = true;
                break;
            }
        }
        
        if (foundItemWithProducts)
        {
            await Page.Locator("button.btn-cancel").ClickAsync();
        }
        else
        {
            Assert.Warn("Aucune marque/type avec produits trouvé pour tester l'avertissement");
        }
    }

    [Test]
    public async Task Test06_CancelDeleteClosesModal()
    {
        await Page.WaitForSelectorAsync(".list-container .item-list li");
        var firstDeleteBtn = Page.Locator(".item-list li button.btn-delete").First;

        await firstDeleteBtn.ClickAsync();
        await Page.WaitForSelectorAsync(".modal-overlay");
        await Expect(Page.Locator(".modal-overlay")).ToBeVisibleAsync();

        await Page.Locator("button.btn-cancel").ClickAsync();

        await Expect(Page.Locator(".modal-overlay")).Not.ToBeVisibleAsync();
    }

    [Test]
    public async Task Test07_DeleteTypeModalOpens()
    {
        await Page.WaitForSelectorAsync(".list-container .item-list li");
        var typesList = Page.Locator(".list-container").Nth(1);
        var firstTypeDeleteBtn = typesList.Locator(".item-list li button.btn-delete").First;

        await firstTypeDeleteBtn.ClickAsync();
        await Page.WaitForSelectorAsync(".modal-overlay");

        await Expect(Page.Locator(".modal-overlay")).ToBeVisibleAsync();
        await Expect(Page.Locator(".modal-question")).ToContainTextAsync("le type");
        await Expect(Page.Locator("button.btn-danger")).ToContainTextAsync("Supprimer");
    }

    [TearDown]
    public async Task TearDown()
    {
        if (await Page.Locator(".modal-overlay").IsVisibleAsync())
        {
            await Page.Locator("button.btn-cancel").ClickAsync();
        }

        if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            await TakeScreenshot($"ReferencesPage_{TestContext.CurrentContext.Test.Name}_Failed");
        }
    }
}
