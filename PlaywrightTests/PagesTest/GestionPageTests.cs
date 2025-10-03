using Microsoft.Playwright;
using NUnit.Framework;

namespace TD1Front.E2ETests;

[TestFixture]
public class GestionPageTests : BaseTest
{
    [SetUp]
    public async Task NavigateToGestionPage()
    {
        await Page.GotoAsync("/gestion");
        await WaitForLoadingToComplete();
    }

    [Test]
    public async Task Test01_PageLoadsWithAllForms()
    {
        await Expect(Page.Locator("h1")).ToContainTextAsync("Gestion");
        
        await Expect(Page.Locator("text=Ajouter une marque")).ToBeVisibleAsync();
        await Expect(Page.Locator("text=Ajouter un type de produit")).ToBeVisibleAsync();
        await Expect(Page.Locator("text=Ajouter un produit")).ToBeVisibleAsync();
        
        await Expect(Page.Locator("button:has-text('Ajouter marque')")).ToBeVisibleAsync();
        await Expect(Page.Locator("button:has-text('Ajouter type')")).ToBeVisibleAsync();
        await Expect(Page.Locator("button:has-text('Ajouter produit')")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Test02_AddNewBrandSuccessfully()
    {
        var brandName = $"TestMarque_{DateTime.Now:yyyyMMddHHmmss}";
        var brandInput = Page.Locator("input[placeholder='Nom de la marque']");
        var submitButton = Page.Locator("button:has-text('Ajouter marque')");

        await brandInput.FillAsync(brandName);
        await submitButton.ClickAsync();

        await WaitForLoadingToComplete();

        await Expect(brandInput).ToHaveValueAsync("");

        var inputValue = await brandInput.InputValueAsync();
        Assert.That(inputValue, Is.Empty, "Le champ devrait être vidé après l'ajout");
    }

    [Test]
    public async Task Test03_AddNewTypeSuccessfully()
    {
        var typeName = $"TestType_{DateTime.Now:yyyyMMddHHmmss}";
        var typeInput = Page.Locator("input[placeholder='Nom du type']");
        var submitButton = Page.Locator("button:has-text('Ajouter type')");

        await typeInput.FillAsync(typeName);
        await submitButton.ClickAsync();
        
        await WaitForLoadingToComplete();

        await Expect(typeInput).ToHaveValueAsync("");

        var inputValue = await typeInput.InputValueAsync();
        Assert.That(inputValue, Is.Empty, "Le champ devrait être vidé après l'ajout");
    }

    [Test]
    public async Task Test04_AddNewProductFormHasAllFields()
    {
        var formSection = Page.Locator("text=Ajouter un produit").Locator("..");

        await Expect(formSection.Locator("label:has-text('Nom')").Locator("input")).ToBeVisibleAsync();
        await Expect(formSection.Locator("label:has-text('Description')").Locator("input")).ToBeVisibleAsync();
        await Expect(formSection.Locator("label:has-text('Stock Réel')").Locator("input")).ToBeVisibleAsync();
        await Expect(formSection.Locator("label:has-text('Stock Mini')").Locator("input")).ToBeVisibleAsync();
        await Expect(formSection.Locator("label:has-text('Stock Maxi')").Locator("input")).ToBeVisibleAsync();
        await Expect(formSection.Locator("label:has-text('URL photo')").Locator("input")).ToBeVisibleAsync();
        await Expect(formSection.Locator("label:has-text('Marque')").Locator("select")).ToBeVisibleAsync();
        await Expect(formSection.Locator("label:has-text('Type de produit')").Locator("select")).ToBeVisibleAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            await TakeScreenshot($"GestionPage_{TestContext.CurrentContext.Test.Name}_Failed");
        }
    }
}
