namespace Sergeychik.UI.Services;

public class MemoryCategoryService : ICategoryService
{
    public Task<ResponseData<List<Drink>>>
        GetCategoryListAsync()
    {
        var drinks = new List<Drink>
        {
            new Drink
            {
                Id = 1,
                Name = "Мохито", NormalizedName = "mojito"
            },
            new Drink
            {
                Id = 2,
                Name = "Тропический пунш", NormalizedName = "tropical-punch"
            },
            new Drink
            {
                Id = 3,
                Name = "Клубничный лимонад", NormalizedName = "strawberry-lemonade"
            }
        };
        return Task.FromResult(ResponseData<List<Drink>>.OK(drinks));
    }
}