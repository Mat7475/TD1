using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TD1Front.Models.DTOs;
using TD1Front.Models.Entities;
using TD1Front.Service.Implementation;
using TD1Front.Service.Interface;
using TD1Front.ViewModels;

namespace TD1Front
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            builder.Services.AddScoped<IWebService<ProduitDto>>(sp =>
                new WebServiceGeneric<ProduitDto>(new HttpClient(), "Produits"));
            builder.Services.AddScoped<IWebService<ProduitDetailDto>>(sp =>
                new WebServiceGeneric<ProduitDetailDto>(new HttpClient(), "Produits"));
            builder.Services.AddScoped<IWebService<ProduitPostDTO>>(sp =>
                new WebServiceGeneric<ProduitPostDTO>(new HttpClient(), "Produits"));

            builder.Services.AddScoped<IWebService<MarqueDto>>(sp =>
                new WebServiceGeneric<MarqueDto>(new HttpClient(), "Marques"));
            builder.Services.AddScoped<IWebService<Marque>>(sp =>
                new WebServiceGeneric<Marque>(new HttpClient(), "Marques"));

            builder.Services.AddScoped<IWebService<TypeProduitDto>>(sp =>
                new WebServiceGeneric<TypeProduitDto>(new HttpClient(), "TypeProduits"));
            builder.Services.AddScoped<IWebService<TypeProduit>>(sp =>
                new WebServiceGeneric<TypeProduit>(new HttpClient(), "TypeProduits"));

            builder.Services.AddScoped<ProduitViewModel>();
            builder.Services.AddScoped<GestionViewModel>();
            builder.Services.AddScoped<ReferencesViewModel>();

            await builder.Build().RunAsync();
        }
    }
}