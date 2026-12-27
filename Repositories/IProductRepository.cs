using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Models;

namespace Client.Repositories;

public interface IProductRepository
{
    Task<List<Products>> GetAllAsync();
    Task AddAsync(Products product);
    Task DeleteAsync(Guid id);
}
