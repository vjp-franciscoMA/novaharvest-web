using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class SurplusModel : PageModel
{
    public Surplus Surplus { get; private set; } = null!;

    public IActionResult OnGet(int id)
    {
        Surplus? surplus = Catalog.FindById(id);

        if (surplus is null)
        {
            return NotFound();
        }

        Surplus = surplus;
        
        return Page();
    }
}