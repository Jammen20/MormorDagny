using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Data;
using Client.Models;
using Microsoft.EntityFrameworkCore;

namespace Client.Repositories;

public class IngredientRepository : IIngredientRepository
{
    private readonly BakeryDbContext _context;

    public IngredientRepository(BakeryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Ingredients>> GetAllAsync()
    {
        return await _context.Ingredients
            .Include(i => i.Supplier)
            .ToListAsync();
    }

    public async Task AddAsync(Ingredients ingredient)
    {
        _context.Ingredients.Add(ingredient);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Ingredients ingredient)
    {
        var existingIngredient = await _context.Ingredients
            .FindAsync(ingredient.Id);

        if (existingIngredient is null)
            return;

        existingIngredient.PricePerKg = ingredient.PricePerKg;
        existingIngredient.SupplierId = ingredient.SupplierId;

        await _context.SaveChangesAsync();
    }
}