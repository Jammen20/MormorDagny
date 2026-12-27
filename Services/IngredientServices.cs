using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Models;
using Client.Repositories;

namespace Client.Services;

public class IngredientServices
{
    private readonly IIngredientRepository _repository;

    public IngredientServices(IIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<IngredientDto>> GetAll()
    {
        var ingredients = await _repository.GetAllAsync();

        return ingredients.Select(i => new IngredientDto
        {
            Id = i.Id,
            ArticleNumber = i.ArticleNumber,
            Name = i.Name,
            PricePerKg = i.PricePerKg,
            StockQuantityKg = i.StockQuantityKg,
            SupplierId = i.SupplierId,
            SupplierName = i.Supplier?.Name ?? "Ingen leverantör"
        }).ToList();
    }

    public async Task Add(IngredientDto dto)
    {
        var ingredient = new Ingredients
        {
            Id = Guid.NewGuid(),
            ArticleNumber = dto.ArticleNumber,
            Name = dto.Name,
            PricePerKg = dto.PricePerKg,
            StockQuantityKg = dto.StockQuantityKg,
            SupplierId = dto.SupplierId
        };

        await _repository.AddAsync(ingredient);
    }

    public async Task Update(IngredientDto dto)
    {
        var ingredient = new Ingredients
        {
            Id = dto.Id,
            ArticleNumber = dto.ArticleNumber,
            Name = dto.Name,
            PricePerKg = dto.PricePerKg,
            StockQuantityKg = dto.StockQuantityKg,
            SupplierId = dto.SupplierId
        };

        await _repository.UpdateAsync(ingredient);
    }
}