using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Client.Data;
using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Client.DTOs;
using Client.Repositories;

namespace Client.ViewModels;

public partial class RecipeIngredientsViewModel : ViewModelBase
{
    private readonly RecipeIngredientServices _recipeIngredientService;
    private readonly IngredientServices _ingredientService;
    private readonly ProductServices _productService;

    [ObservableProperty]
    private IngredientDto? selectedIngredient;
    [ObservableProperty]
    private ProductDto? selectedProduct;
    [ObservableProperty]
    private string amountKg = "";

    public ObservableCollection<RecipeIngredientDto> RecipeIngredients { get; set; } = [];
    public ObservableCollection<IngredientDto> Ingredients { get; set; } = [];
    public ObservableCollection<ProductDto> Products { get; set; } = [];

    public RecipeIngredientsViewModel()
    {
        _recipeIngredientService = new RecipeIngredientServices(
            new RecipeIngredientRepository(new BakeryDbContext()));

        _ingredientService = new IngredientServices(
            new IngredientRepository(new BakeryDbContext()));

        _productService = new ProductServices(
            new ProductRepository(new BakeryDbContext()));

        _ = LoadData();
    }

    [RelayCommand]
    private async Task LoadData()
    {
        var recipeIngredients = await _recipeIngredientService.GetAll();
        var ingredients = await _ingredientService.GetAll();
        var products = await _productService.GetAll();

        RecipeIngredients.Clear();
        Ingredients.Clear();
        Products.Clear();

        foreach (var recipeIngredient in recipeIngredients)
            RecipeIngredients.Add(recipeIngredient);

        foreach (var ingredient in ingredients)
            Ingredients.Add(ingredient);

        foreach (var product in products)
            Products.Add(product);
    }

    [RelayCommand]
    private async Task AddRecipeIngredient()
    {
        if (SelectedIngredient is null)
            return;

        if (SelectedProduct is null)
            return;

        if (string.IsNullOrWhiteSpace(AmountKg))
            return;

        var recipeIngredient = new RecipeIngredientDto
        {
            IngredientId = SelectedIngredient.Id,
            ProductId = SelectedProduct.Id,
            AmountKg = decimal.Parse(AmountKg.Replace(',', '.'), CultureInfo.InvariantCulture)

        };

        await _recipeIngredientService.Add(recipeIngredient);

        SelectedIngredient = null;
        AmountKg = "";

        await LoadData();
    }

    public IEnumerable<IGrouping<string, RecipeIngredientDto>> GroupedRecipes =>
    RecipeIngredients.GroupBy(r => r.ProductName);
}
