using Microsoft.AspNetCore.Mvc;

namespace TD1.Models.Repository
{
    public interface IProduitRepository : IDataRepository<Produit>
    {

            Task<ActionResult<IEnumerable<Produit>>> GetByFilters(string str = null, int idType = 0, int idMarque = 0);
    }

}
