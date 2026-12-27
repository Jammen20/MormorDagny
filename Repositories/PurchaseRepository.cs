using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Data;
using Client.Models;
using Microsoft.EntityFrameworkCore;

namespace Client.Repositories;

public class PurchaseRepository : IPurchaseRepository
{
    private readonly BakeryDbContext _context;

    public PurchaseRepository(BakeryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Purchases>> GetAllAsync()
    {
        return await _context.Purchases
            .AsNoTracking()
            .Include(p => p.Ingredient)
            .ToListAsync();
    }

    // Inköpet och det nya lagersaldot sparas tillsammans
    public async Task AddAsync(Purchases purchase)
    {
        var ingredient = await _context.Ingredients.FindAsync(purchase.IngredientId);

        if (ingredient is null)
            return;

        await _context.Entry(ingredient).ReloadAsync();
        ingredient.StockQuantityKg += purchase.QuantityKg;
        _context.Purchases.Add(purchase);

        await _context.SaveChangesAsync();
    }
}
