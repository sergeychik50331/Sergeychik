namespace Sergeychik.UI.Services;

public interface IProductService
{
    // Получение списка ингредиентов
    public Task<ResponseData<List<Ingredient>>>
        GetProductListAsync(string? category);
    // Получение ингредиента по идентификатору
    public Task<ResponseData<Ingredient>>
        GetProductByIdAsync(int id);
    // Обновление ингредиента
    public Task UpdateProductAsync(
        int id, Ingredient product, IFormFile? formFile);

    // Удаление ингредиента
    public Task DeleteProductAsync(int id);
    // Создание ингредиента
    public Task<ResponseData<Ingredient>>
        CreateProductAsync(
            Ingredient product, IFormFile? formFile);
}