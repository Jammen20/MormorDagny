using System;

namespace Client.DTOs;

public class IngredientDto
{
    public Guid Id { get; set; }
    public string ArticleNumber { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal PricePerKg { get; set; }
    public double StockQuantityKg { get; set; }
    public Guid? SupplierId { get; set; }
    public string SupplierName { get; set; } = "";
}
