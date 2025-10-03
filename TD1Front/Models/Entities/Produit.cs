using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TD1Front.Models.Entities
{
    [Table("produit")]
    public class Produit
    {
        [Key]
        [Column("idproduit")]
        public int IdProduit { get; set; }

        [Column("nom")]
        public string? Nom { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("idmarque")]
        public int IdMarque { get; set; }

        [Column("idtypeproduit")]
        public int IdTypeProduit { get; set; }

        [Column("stockReel")]
        public int StockReel { get; set; }

        [Column("stockMini")]
        public int StockMini { get; set; }

        [Column("StockMaxi")]
        public int StockMaxi { get; set; }

        [Column("nomPhoto")]
        public string? NomPhoto { get; set; }

        [Column("UrlPhoto")]
        public string? UrlPhoto { get; set; }

        [ForeignKey("IdMarque")]
        [InverseProperty(nameof(Marque.Produits))]
        public virtual Marque? MarqueNav { get; set; } = null!;

        [ForeignKey("IdTypeProduit")]
        [InverseProperty(nameof(TypeProduit.Produits))]
        public virtual TypeProduit? TypeProduitsNav { get; set; } = null!;
    }
}
