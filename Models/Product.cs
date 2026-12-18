namespace GdgBackendShop.Models;

/// <summary>
/// Represents a product displayed in the mini shop.
/// </summary>
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Category { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
