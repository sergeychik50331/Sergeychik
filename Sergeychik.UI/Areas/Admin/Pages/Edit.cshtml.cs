using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sergeychik.UI.Services;
using Microsoft.AspNetCore.Authorization;

namespace Sergeychik.UI.Areas.Admin.Pages;

[Authorize(Policy = "admin")]
public class EditModel(
    IProductService productService,
    ICategoryService categoryService) : PageModel
{
    [BindProperty]
    public Ingredient Ingredient { get; set; } = new();
    private async Task LoadDrinksAsync()
    {
        var response = await categoryService.GetCategoryListAsync();

        ViewData["DrinkId"] = new SelectList(response.Data ?? new List<Drink>(),
            "Id", "Name", Ingredient.DrinkId);
    }
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var response = await productService.GetProductByIdAsync(id.Value);
        if (!response.Success || response.Data == null)
            return NotFound(response.ErrorMessage);
        Ingredient = response.Data;
        await LoadDrinksAsync();
        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (Ingredient.StockQuantity < 0)
        {
            ModelState.AddModelError("Ingredient.StockQuantity",
                "Запас не может быть отрицательным");
        }
        if (!ModelState.IsValid)
        {
            await LoadDrinksAsync();
            return Page();
        }
        try
        {
            await productService.UpdateProductAsync(Ingredient.Id, Ingredient, null);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadDrinksAsync();
            return Page();
        }
        return RedirectToPage("./Index");
    }
}