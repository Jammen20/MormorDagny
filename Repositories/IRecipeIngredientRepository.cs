using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Models;

namespace Client.Repositories;

public interface IRecipeIngredientRepository
{
    Task<List<RecipeIngredients>> GetAllAsync();
    Task<bool> ExistsAsync(Guid productId, Guid ingredientId);
    Task AddAsync(RecipeIngredients recipeIngredient);
    Task DeleteAsync(Guid productId, Guid ingredientId);
}
