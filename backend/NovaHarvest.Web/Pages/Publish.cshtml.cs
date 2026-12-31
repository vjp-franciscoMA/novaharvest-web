using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class PublishModel : PageModel
{
    [BindProperty]
    [Display(Name = "Producto")]
    public string Product { get; set; } = "";

    [BindProperty]
    [Display(Name = "Categoría")]
    public string Category { get; set; } = "";

    [BindProperty]
    [Display(Name = "Productor")]
    public string Producer { get; set; } = "";

    [BindProperty]
    [Display(Name = "Pueblo")]
    public string Village { get; set; } = "";

    [BindProperty]
    [Display(Name = "Fecha de cosecha")]
    public DateTime HarvestDate { get; set; }

    [BindProperty]
    [Display(Name = "Kilos disponibles")]
    public int AvailableKg { get; set; }

    [BindProperty]
    [Display(Name = "Precio por kg")]
    public decimal PricePerKg { get; set; }

    [BindProperty]
    [Display(Name = "Nota")]
    public string? Note { get; set; }

    public void OnGet()
    {
        HarvestDate = DateTime.Today;
    }

    public IActionResult OnPost()
    {
        Catalog.Add(Product, Category, Producer, Village, HarvestDate, AvailableKg, PricePerKg, Note);
        return RedirectToPage("/Catalog");
    }
}