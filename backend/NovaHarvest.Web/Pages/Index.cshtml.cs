using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class IndexModel : PageModel
{
    public int SurplusCount { get; private set; }
    public int AvailableCount { get; private set; }
    public int LowStockCount { get; private set; }
    public int OutOfStockCount { get; private set; }
    public decimal TotalValue { get; private set; }
    public Surplus? MostUrgent { get; private set; }

    public void OnGet()
    {
        SurplusCount = Catalog.Surpluses.Count;
        AvailableCount = Catalog.CountByStatus("Disponible");
        LowStockCount = Catalog.CountByStatus("¡Últimos kilos!");
        OutOfStockCount = Catalog.CountByStatus("Agotado");
        TotalValue = Catalog.TotalValue();
        MostUrgent = Catalog.MostUrgent();
    }
}