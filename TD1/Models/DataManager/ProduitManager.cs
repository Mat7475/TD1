using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TD1.Models.EntityFramework;
using TD1.Models.Repository;

namespace TD1.Models.DataManager
{
    public class ProduitManager : BaseManager<Produit>, IProduitRepository
    {
        private readonly AppDbContext _produitContext;

        public ProduitManager(AppDbContext context) : base(context)
        {
            _produitContext = context;
        }

        public override async Task<ActionResult<IEnumerable<Produit>>> GetAllAsync()
        {
            return await _produitContext.Produits.Include(p => p.MarqueNav).Include(p => p.TypeProduitsNav).ToListAsync();
        }

        public override async Task<ActionResult<Produit?>> GetByIdAsync(int id)
        {
            var produit = await _dbSet.Include(p => p.MarqueNav).Include(p => p.TypeProduitsNav).FirstOrDefaultAsync(p => p.IdProduit == id);

            return produit;
        }

        // Seule méthode à implémenter
        public override async Task<ActionResult<Produit>> GetByStringAsync(string str)
        {
            return await _produitContext.Produits.FirstOrDefaultAsync(u => u.Nom.ToUpper() == str.ToUpper());
        }

        public async Task<ActionResult<IEnumerable<Produit>>> GetByFilters(string str = null, int idType = 0, int idMarque = 0)
        {
            // Commence avec tous les produits
            var query = _produitContext.Produits
                .Include(p => p.MarqueNav)
                .Include(p => p.TypeProduitsNav)
                .AsQueryable();

            // Filtre par nom si une chaîne de recherche est fournie
            if (!string.IsNullOrEmpty(str))
            {
                query = query.Where(p => p.Nom.Contains(str) ||
                                       p.Description.Contains(str));
            }

            // Filtre par type de produit si spécifié
            if (idType > 0)
            {
                query = query.Where(p => p.IdTypeProduit == idType);
            }

            // Filtre par marque si spécifiée
            if (idMarque > 0)
            {
                query = query.Where(p => p.IdMarque == idMarque);
            }

            // Exécute la requête et retourne les résultats
            return await query.ToListAsync();
        }
    }
}