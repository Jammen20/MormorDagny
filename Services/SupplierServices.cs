using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Models;
using Client.Repositories;

namespace Client.Services;

public class SupplierServices
{
    private readonly ISupplierRepository _repository;

    public SupplierServices(ISupplierRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<SupplierDto>> GetAll()
    {
        var suppliers = await _repository.GetAllAsync();

        return suppliers.Select(s => new SupplierDto
        {
            Id = s.Id,
            Name = s.Name,
            Street = s.Address.Street,
            PostalCode = s.Address.PostalCode,
            City = s.Address.City,
            ContactPerson = s.ContactPerson,
            PhoneNumber = s.PhoneNumber,
            Email = s.Email
        }).ToList();
    }

    public async Task Add(SupplierDto dto)
    {
        var supplier = new Supplier
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Address = new Address
            {
                Id = Guid.NewGuid(),
                Street = dto.Street,
                PostalCode = dto.PostalCode,
                City = dto.City
            },
            ContactPerson = dto.ContactPerson,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email
        };

        await _repository.AddAsync(supplier);
    }

    public async Task Delete(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}