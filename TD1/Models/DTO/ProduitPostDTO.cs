namespace TD1.Models.DTO
{
    public class ProduitPostDTO
    {
        public int IdProduit { get; set; }
        public string? Nom { get; set; }
        public string? Type { get; set; }
        public string? Marque { get; set; }
        public string? Description { get; set; }
        public string? UrlPhoto { get; set; }
        public int StockReel { get; set; }
        public int StockMini { get; set; }
        public int StockMaxi { get; set; }
    }
}
