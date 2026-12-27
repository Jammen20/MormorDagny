using System;

namespace Client.DTOs;

public class RecipeIngredientDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public Guid IngredientId { get; set; }
    public string IngredientName { get; set; } = "";
    public decimal AmountKg { get; set; }
}
