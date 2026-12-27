using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Client.Data;
using Client.DTOs;
using Client.Repositories;
using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class IngredientsViewModel : ViewModelBase
{
    private readonly IngredientServices _ingredientService;
    private readonly SupplierServices _supplierService;

    [ObservableProperty]
    private string articleNumber = "";

    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private string pricePerKg = "";

    [ObservableProperty]
    private string stockQuantityKg = "";

    [ObservableProperty]
    private SupplierDto? selectedSupplier;

    [ObservableProperty]
    private IngredientDto? selectedIngredient;

    public ObservableCollection<IngredientDto> Ingredients { get; } = [];
    public ObservableCollection<SupplierDto> Suppliers { get; } = [];

    public IngredientsViewModel()
    {
        var ingredientRepository = new IngredientRepository(new BakeryDbContext());
        var supplierRepository = new SupplierRepository(new BakeryDbContext());

        _ingredientService = new IngredientServices(ingredientRepository);
        _supplierService = new SupplierServices(supplierRepository);

        _ = LoadData();
    }

    partial void OnSelectedIngredientChanged(IngredientDto? value)
    {
        if (value is null)
            return;

        ArticleNumber = value.ArticleNumber;
        Name = value.Name;
        PricePerKg = value.PricePerKg.ToString();
        StockQuantityKg = value.StockQuantityKg.ToString();

        SelectedSupplier = Suppliers.FirstOrDefault(
            s => s.Id == value.SupplierId);
    }

    [RelayCommand]
    private async Task LoadData()
    {
        var ingredients = await _ingredientService.GetAll();
        var suppliers = await _supplierService.GetAll();

        Ingredients.Clear();
        Suppliers.Clear();

        foreach (var ingredient in ingredients)
            Ingredients.Add(ingredient);

        foreach (var supplier in suppliers)
            Suppliers.Add(supplier);
    }

    [RelayCommand]
    private async Task AddIngredient()
    {
        if (string.IsNullOrWhiteSpace(ArticleNumber) ||
            string.IsNullOrWhiteSpace(Name) ||
            SelectedSupplier is null)
            return;

        if (!decimal.TryParse(
            PricePerKg.Replace(',', '.'),
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out decimal price))
            return;

        if (!double.TryParse(
            StockQuantityKg.Replace(',', '.'),
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out double quantity))
            return;

        var dto = new IngredientDto
        {
            ArticleNumber = ArticleNumber,
            Name = Name,
            PricePerKg = price,
            StockQuantityKg = quantity,
            SupplierId = SelectedSupplier.Id
        };

        await _ingredientService.Add(dto);
        await LoadData();
    }

    [RelayCommand]
    private async Task UpdateIngredient()
    {
        if (SelectedIngredient is null)
            return;

        if (!decimal.TryParse(
            PricePerKg.Replace(',', '.'),
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out decimal price))
            return;

        var dto = new IngredientDto
        {
            Id = SelectedIngredient.Id,
            ArticleNumber = ArticleNumber,
            Name = Name,
            PricePerKg = price,
            StockQuantityKg = SelectedIngredient.StockQuantityKg,
            SupplierId = SelectedSupplier?.Id
        };

        await _ingredientService.Update(dto);
        await LoadData();
    }
}