using System;

namespace Client.DTOs;

public class PurchaseDto
{
    public Guid Id { get; set; }
    public Guid IngredientId { get; set; }
    public string IngredientName { get; set; } = "";
    public double QuantityKg { get; set; }
    public DateTime PurchaseDate { get; set; }
}
