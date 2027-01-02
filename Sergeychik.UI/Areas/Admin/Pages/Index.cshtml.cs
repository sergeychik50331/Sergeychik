using Microsoft.AspNetCore.Mvc.RazorPages;
using Sergeychik.UI.Services;
using Microsoft.AspNetCore.Authorization;

namespace Sergeychik.UI.Areas.Admin.Pages;

[Authorize(Policy = "admin")]
public class IndexModel(
    IProductService productService) : PageModel
{
    public IList<Ingredient> Ingredient { get; set; }
        = new List<Ingredient>();

    public async Task OnGetAsync()
    {
        var response = await productService
            .GetProductListAsync(null);

        if (response.Success && response.Data != null)
        {
            Ingredient = response.Data;
        }
        else
        {
            ViewData["Error"] = response.ErrorMessage;
        }
    }
}