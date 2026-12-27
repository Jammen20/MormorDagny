using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Models;
using Client.Repositories;

namespace Client.Services;

public class PurchaseServices
{
    private readonly IPurchaseRepository _repository;

    public PurchaseServices(IPurchaseRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PurchaseDto>> GetAll()
    {
        var purchases = await _repository.GetAllAsync();

        return purchases.Select(p => new PurchaseDto
        {
            Id = p.Id,
            IngredientId = p.IngredientId,
            IngredientName = p.Ingredient.Name,
            QuantityKg = p.QuantityKg,
            PurchaseDate = p.PurchaseDate
        }).ToList();
    }

    public async Task Add(PurchaseDto dto)
    {
        var purchase = new Purchases
        {
            Id = Guid.NewGuid(),
            IngredientId = dto.IngredientId,
            QuantityKg = dto.QuantityKg,
            PurchaseDate = DateTime.UtcNow
        };

        await _repository.AddAsync(purchase);
    }
}
