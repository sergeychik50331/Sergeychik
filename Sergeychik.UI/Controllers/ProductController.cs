using Microsoft.AspNetCore.Mvc;
using Sergeychik.UI.Services;
namespace Sergeychik.UI.Controllers;
public class ProductController(ICategoryService categoryService, IProductService productService) : Controller
{
    public async Task<IActionResult> Index(string? category)
    {
        var categoriesResponse = await categoryService.GetCategoryListAsync();
        if (!categoriesResponse.Success || categoriesResponse.Data == null)
        {
            return NotFound(categoriesResponse.ErrorMessage);
        }
        ViewData["categories"] = categoriesResponse.Data;
        var currentCategory = category == null? "Все" : categoriesResponse.Data
                .FirstOrDefault(d => d.NormalizedName == category)?.Name;
        ViewData["currentCategory"] = currentCategory ?? "Коктейль не найден";
        var productResponse = await productService
            .GetProductListAsync(category);
        if (!productResponse.Success)
        {
            ViewData["Error"] = productResponse.ErrorMessage;
        }
        return View(
            productResponse.Data ?? new List<Ingredient>());
    }
}