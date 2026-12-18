using GdgBackendShop.Models;

namespace GdgBackendShop.ViewModels;

/// <summary>
/// Carries the products and active filters to the product list page.
/// </summary>
public class ProductListViewModel
{
    public IReadOnlyList<Product> Products { get; set; } = Array.Empty<Product>();

    public IReadOnlyList<string> Categories { get; set; } = Array.Empty<string>();

    public string? SearchTerm { get; set; }

    public string? SelectedCategory { get; set; }
}
