using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sergeychik.UI.Services;
using Microsoft.AspNetCore.Authorization;

namespace Sergeychik.UI.Areas.Admin.Pages;

[Authorize(Policy = "admin")]
public class CreateModel(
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
    public async Task<IActionResult> OnGetAsync()
    {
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
        var response = await productService.CreateProductAsync(Ingredient, null);
        if (!response.Success)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Ошибка создания");
            await LoadDrinksAsync();
            return Page();
        }
        return RedirectToPage("./Index");
    }
}