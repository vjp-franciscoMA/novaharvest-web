using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class CatalogModel : PageModel
{
    public string? Search { get; private set; }
    public string? Category { get; private set; }
    public string? Village { get; private set; }
    public bool HideOutOfStock { get; private set; }

    public List<Surplus> Surpluses { get; private set; } = [];
    public decimal TotalValue { get; private set; }
    public Dictionary<string, int> KgByCategory { get; private set; } = [];

    public void OnGet(string? search, string? category, string? village, bool hideOutOfStock)
    {
        Search = search;
        Category = category;
        Village = village;
        HideOutOfStock = hideOutOfStock;

        Surpluses = Catalog.Search(search, category, village, hideOutOfStock);
        TotalValue = Surpluses.Sum(s => s.SurplusValue);

        KgByCategory = Surpluses
            .GroupBy(s => s.Category)
            .ToDictionary(g => g.Key, g => g.Sum(s => s.RemainingKg));
    }
}