namespace Sergeychik.UI.Services;

public interface ICategoryService
{
    // Получение списка всех коктейлей
    public Task<ResponseData<List<Drink>>>
        GetCategoryListAsync();
}