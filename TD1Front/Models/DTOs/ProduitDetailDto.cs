namespace TD1Front.Models.DTOs
{


    public class ProduitDetailDto
    {
        public int IdProduit { get; set; }
        public string? Nom { get; set; }
        public string? Type { get; set; }
        public string? Marque { get; set; }
        public string? Description { get; set; }
        public string? NomPhoto { get; set; }
        public string? UrlPhoto { get; set; }
        public int Stock { get; set; }
        public bool EnReappro { get; set; }
    }
}