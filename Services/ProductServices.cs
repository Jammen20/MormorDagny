using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Models;
using Client.Repositories;

namespace Client.Services;

public class ProductServices
{
    private readonly IProductRepository _repository;

    public ProductServices(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ProductDto>> GetAll()
    {
        var products = await _repository.GetAllAsync();

        return products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name
        }).ToList();
    }

    public async Task Add(ProductDto dto)
    {
        var product = new Products
        {
            Id = Guid.NewGuid(),
            Name = dto.Name
        };

        await _repository.AddAsync(product);
    }

    public async Task Delete(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}
