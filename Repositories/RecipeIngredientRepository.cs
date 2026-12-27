using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Data;
using Client.Models;
using Microsoft.EntityFrameworkCore;

namespace Client.Repositories;

public class RecipeIngredientRepository : IRecipeIngredientRepository
{
    private readonly BakeryDbContext _context;

    public RecipeIngredientRepository(BakeryDbContext context)
    {
        _context = context;
    }

    public async Task<List<RecipeIngredients>> GetAllAsync()
    {
        return await _context.RecipeIngredients
            .AsNoTracking()
            .Include(r => r.Product)
            .Include(r => r.Ingredient)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(Guid productId, Guid ingredientId)
    {
        return await _context.RecipeIngredients
            .AnyAsync(r => r.ProductId == productId && r.IngredientId == ingredientId);
    }

    public async Task AddAsync(RecipeIngredients recipeIngredient)
    {
        _context.RecipeIngredients.Add(recipeIngredient);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid productId, Guid ingredientId)
    {
        var recipeIngredient = await _context.RecipeIngredients
            .FindAsync(productId, ingredientId);

        if (recipeIngredient != null)
        {
            _context.RecipeIngredients.Remove(recipeIngredient);
            await _context.SaveChangesAsync();
        }
    }
}
