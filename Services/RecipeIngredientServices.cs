using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Models;
using Client.Repositories;

namespace Client.Services;

public class RecipeIngredientServices
{
    private readonly IRecipeIngredientRepository _repository;

    public RecipeIngredientServices(IRecipeIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<RecipeIngredientDto>> GetAll()
    {
        var recipeIngredients = await _repository.GetAllAsync();

        return recipeIngredients.Select(r => new RecipeIngredientDto
        {
            ProductId = r.ProductId,
            ProductName = r.Product.Name,
            IngredientId = r.IngredientId,
            IngredientName = r.Ingredient.Name,
            AmountKg = r.AmountKg
        }).ToList();
    }

    public async Task Add(RecipeIngredientDto dto)
    {
        // En råvara får bara finnas en gång i samma recept
        if (await _repository.ExistsAsync(dto.ProductId, dto.IngredientId))
            return;

        var recipeIngredient = new RecipeIngredients
        {
            ProductId = dto.ProductId,
            IngredientId = dto.IngredientId,
            AmountKg = dto.AmountKg
        };

        await _repository.AddAsync(recipeIngredient);
    }

    public async Task Delete(Guid productId, Guid ingredientId)
    {
        await _repository.DeleteAsync(productId, ingredientId);
    }
}
