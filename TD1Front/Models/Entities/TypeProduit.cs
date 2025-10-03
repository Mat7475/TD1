using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TD1Front.Models.Entities
{
    [Table("typeproduit")]
    public class TypeProduit
    {
        [Key]
        [Column("idtypeproduit")]
        public int IdTypeProduit { get; set; }

        [Column("nom")]
        public string? Nom { get; set; }

        [InverseProperty(nameof(Produit.TypeProduitsNav))]
        public virtual ICollection<Produit> Produits { get; set; } = new List<Produit>();
    }
}
