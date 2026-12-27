using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Models;

namespace Client.Repositories;

public interface IPurchaseRepository
{
    Task<List<Purchases>> GetAllAsync();
    Task AddAsync(Purchases purchase);
}
