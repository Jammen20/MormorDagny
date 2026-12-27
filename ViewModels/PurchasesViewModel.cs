using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading.Tasks;
using Client.Data;
using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Client.DTOs;
using Client.Repositories;

namespace Client.ViewModels;

public partial class PurchasesViewModel : ViewModelBase
{
    private readonly PurchaseServices _purchaseService;
    private readonly IngredientServices _ingredientService;

    [ObservableProperty]
    private IngredientDto? selectedIngredient;

    [ObservableProperty]
    private string quantityKg = "";

    public ObservableCollection<PurchaseDto> Purchases { get; } = [];

    public ObservableCollection<IngredientDto> Ingredients { get; } = [];

    public PurchasesViewModel()
    {
        _purchaseService = new PurchaseServices(
            new PurchaseRepository(new BakeryDbContext()));

        _ingredientService = new IngredientServices(
            new IngredientRepository(new BakeryDbContext()));

        _ = LoadData();
    }

    [RelayCommand]
    private async Task LoadData()
    {
        var purchases = await _purchaseService.GetAll();
        var ingredients = await _ingredientService.GetAll();

        Purchases.Clear();
        Ingredients.Clear();

        foreach (var purchase in purchases)
            Purchases.Add(purchase);

        foreach (var ingredient in ingredients)
            Ingredients.Add(ingredient);
    }

    [RelayCommand]
    private async Task AddPurchase()
    {
        if (SelectedIngredient is null)
            return;

        if (string.IsNullOrWhiteSpace(QuantityKg))
            return;

        var quantity = double.Parse(
            QuantityKg.Replace(',', '.'),
            CultureInfo.InvariantCulture);

        var purchase = new PurchaseDto
        {
            IngredientId = SelectedIngredient.Id,
            QuantityKg = quantity
        };

        await _purchaseService.Add(purchase);

        QuantityKg = "";
        SelectedIngredient = null;

        await LoadData();
    }
}