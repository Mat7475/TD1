using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TD1.Models;
using TD1.Models.DataManager;
using TD1.Models.EntityFramework;

public class MarqueManager : BaseManager<Marque>
{
    private readonly AppDbContext _produitContext;

    public MarqueManager(AppDbContext context) : base(context)
    {
        _produitContext = context;
    }

    public override async Task<ActionResult<IEnumerable<Marque>>> GetAllAsync()
    {
        return await _produitContext.Marques.Include(m => m.Produits).ToListAsync();
    }

    // Seule méthode à implémenter
    public override async Task<ActionResult<Marque>> GetByStringAsync(string str)
    {
        if (string.IsNullOrWhiteSpace(str))
            return new ActionResult<Marque>((Marque)null);

        return await _produitContext.Marques.FirstOrDefaultAsync(m => m.Nom.ToUpper() == str.ToUpper());
    }
}
