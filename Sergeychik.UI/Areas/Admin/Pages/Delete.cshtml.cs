using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sergeychik.UI.Services;
using Microsoft.AspNetCore.Authorization;

namespace Sergeychik.UI.Areas.Admin.Pages;

[Authorize(Policy = "admin")]
public class DeleteModel(
    IProductService productService) : PageModel
{
    public Ingredient Ingredient { get; set; } = default!;
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var response = await productService.GetProductByIdAsync(id.Value);
        if (!response.Success || response.Data == null)
            return NotFound(response.ErrorMessage);
        Ingredient = response.Data;
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null) return NotFound();
        await productService.DeleteProductAsync(id.Value);
        return RedirectToPage("./Index");
    }
}