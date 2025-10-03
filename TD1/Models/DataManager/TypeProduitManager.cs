using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TD1.Models;
using TD1.Models.DataManager;
using TD1.Models.EntityFramework;

public class TypeProduitManager : BaseManager<TypeProduit>
{
    private readonly AppDbContext _produitContext;

    public TypeProduitManager(AppDbContext context) : base(context)
    {
        _produitContext = context;
    }

    public override async Task<ActionResult<IEnumerable<TypeProduit>>> GetAllAsync()
    {
        return await _produitContext.TypeProduit.Include(t => t.Produits).ToListAsync();
    }

    public override async Task<ActionResult<TypeProduit>> GetByStringAsync(string str)
    {
        if (string.IsNullOrWhiteSpace(str))
            return new ActionResult<TypeProduit>((TypeProduit)null);

        return await _produitContext.TypeProduit.FirstOrDefaultAsync(t => t.Nom.ToUpper() == str.ToUpper());
    }
}