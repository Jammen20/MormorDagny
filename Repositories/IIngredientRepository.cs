using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Models;

namespace Client.Repositories;

public interface IIngredientRepository
{
    Task<List<Ingredients>> GetAllAsync();
    Task AddAsync(Ingredients ingredient);
    Task UpdateAsync(Ingredients ingredient);
}