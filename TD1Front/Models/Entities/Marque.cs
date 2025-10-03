using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TD1Front.Models.Entities
{
    [Table("marque")]
    public class Marque
    {
        [Key]
        [Column("idmarque")]
        public int IdMarque { get; set; }

        [Column("nom")]
        public string? Nom { get; set; }

        [InverseProperty(nameof(Produit.MarqueNav))]
        public virtual ICollection<Produit> Produits { get; set; } = new List<Produit>();
    }
}
