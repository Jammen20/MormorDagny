using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Client.Data;
using Client.DTOs;
using Client.Repositories;
using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase
{
    private readonly SupplierServices _supplierService;

    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private string address = "";

    [ObservableProperty]
    private string postalCode = "";

    [ObservableProperty]
    private string city = "";

    [ObservableProperty]
    private string contactPerson = "";

    [ObservableProperty]
    private string phoneNumber = "";

    [ObservableProperty]
    private string email = "";

    [ObservableProperty]
    private SupplierDto? selectedSupplier;

    public ObservableCollection<SupplierDto> Suppliers { get; } = [];

    public SuppliersViewModel()
    {
        var repository = new SupplierRepository(new BakeryDbContext());
        _supplierService = new SupplierServices(repository);

        _ = LoadSuppliers();
    }

    [RelayCommand]
    private async Task LoadSuppliers()
    {
        var suppliers = await _supplierService.GetAll();

        Suppliers.Clear();

        foreach (var supplier in suppliers)
            Suppliers.Add(supplier);
    }

    [RelayCommand]
    private async Task AddSupplier()
    {
        if (string.IsNullOrWhiteSpace(Name) ||
            string.IsNullOrWhiteSpace(Address))
            return;

        var dto = new SupplierDto
        {
            Name = Name,
            Street = Address,
            PostalCode = PostalCode,
            City = City,
            ContactPerson = ContactPerson,
            PhoneNumber = PhoneNumber,
            Email = Email
        };

        await _supplierService.Add(dto);

        Name = "";
        Address = "";
        PostalCode = "";
        City = "";
        ContactPerson = "";
        PhoneNumber = "";
        Email = "";

        await LoadSuppliers();
    }

    [RelayCommand]
    private async Task DeleteSupplier()
    {
        if (SelectedSupplier is null)
            return;

        await _supplierService.Delete(SelectedSupplier.Id);

        SelectedSupplier = null;
        await LoadSuppliers();
    }
}