using GdgBackendShop.Models;
using GdgBackendShop.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GdgBackendShop.Controllers;

public class ProductsController : Controller
{
    // Keep the original list unchanged. Search and category filters work on
    // a separate query, so using a filter never removes products from the shop.
    private static readonly IReadOnlyList<Product> AllProducts = new List<Product>
    {
        new Product
        {
            Id = 1,
            Name = "Wireless Mouse",
            Price = 450m,
            Category = "Electronics",
            Description = "A comfortable wireless mouse with a precise optical sensor and reliable USB receiver."
        },
        new Product
        {
            Id = 2,
            Name = "Laptop Backpack",
            Price = 850m,
            Category = "Accessories",
            Description = "A padded everyday backpack with a dedicated laptop compartment and useful storage pockets."
        },
        new Product
        {
            Id = 3,
            Name = "USB-C Cable",
            Price = 180m,
            Category = "Electronics",
            Description = "A durable USB-C cable for charging and connecting compatible phones, tablets, and laptops."
        },
        new Product
        {
            Id = 4,
            Name = "Developer Notebook",
            Price = 120m,
            Category = "Stationery",
            Description = "A hardcover notebook for coding notes, project plans, diagrams, and daily ideas."
        },
        new Product
        {
            Id = 5,
            Name = "Mechanical Keyboard",
            Price = 1250m,
            Category = "Electronics",
            Description = "A compact mechanical keyboard with tactile keys, designed for comfortable typing and programming."
        },
        new Product
        {
            Id = 6,
            Name = "Desk Organizer",
            Price = 320m,
            Category = "Accessories",
            Description = "A practical desk organizer that keeps pens, cables, and small work essentials in one place."
        }
    };

    // GET: /Products or /Products?search=mouse&category=Electronics
    public IActionResult Index(string? search, string? category)
    {
        var searchTerm = search?.Trim();
        var selectedCategory = category?.Trim();

        IEnumerable<Product> filteredProducts = AllProducts;

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            filteredProducts = filteredProducts.Where(product =>
                product.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                product.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(selectedCategory))
        {
            filteredProducts = filteredProducts.Where(product =>
                string.Equals(product.Category, selectedCategory, StringComparison.OrdinalIgnoreCase));
        }

        var viewModel = new ProductListViewModel
        {
            Products = filteredProducts.ToList(),
            Categories = AllProducts
                .Select(product => product.Category)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(categoryName => categoryName)
                .ToList(),
            SearchTerm = searchTerm,
            SelectedCategory = string.IsNullOrWhiteSpace(selectedCategory) ? null : selectedCategory
        };

        return View(viewModel);
    }

    // GET: /Products/Details/2
    public IActionResult Details(int id)
    {
        var product = AllProducts.FirstOrDefault(item => item.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }
}
