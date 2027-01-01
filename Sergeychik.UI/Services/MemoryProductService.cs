namespace Sergeychik.UI.Services;

public class MemoryProductService : IProductService
{
    private readonly List<Ingredient> _ingredients;
    private readonly List<Drink> _drinks;
    private static readonly object SyncRoot = new();
    private static List<Ingredient>? _sharedIngredients;
    public MemoryProductService(
        ICategoryService categoryService)
    {
        _drinks = categoryService.GetCategoryListAsync().Result.Data ?? new List<Drink>();
        lock (SyncRoot)
        {
            _ingredients = _sharedIngredients ??= SetupData();
        }    
    }
    private List<Ingredient> SetupData()
    {
        return new List<Ingredient>
        {
            new Ingredient
            {
                Id = 1,
                Name = "Лайм",
                Description = "Свежий зелёный лайм",
                StockQuantity = 5,
                Image = "/Images/lime.jpg",
                DrinkId = 1,
                Drink = _drinks.Find(d => d.Id == 1)
            },
            new Ingredient
            {
                Id = 2,
                Name = "Мята",
                Description = "Свежие листья мяты",
                StockQuantity = 2,
                Image = "/Images/mint.jpg",
                DrinkId = 1,
                Drink = _drinks.Find(d => d.Id == 1)
            },
            new Ingredient
            {
                Id = 3,
                Name = "Апельсин",
                Description = "Сочный спелый апельсин",
                StockQuantity = 12,
                Image = "/Images/orange.jpg",
                DrinkId = 2,
                Drink = _drinks.Find(d => d.Id == 2)
            },
            new Ingredient
            {
                Id = 4,
                Name = "Ананас",
                Description = "Свежий ананас",
                StockQuantity = 8,
                Image = "/Images/pineapple.jpg",
                DrinkId = 2,
                Drink = _drinks.Find(d => d.Id == 2)
            },
            new Ingredient
            {
                Id = 5,
                Name = "Клубника",
                Description = "Свежая клубника",
                StockQuantity = 4,
                Image = "/Images/strawberry.jpg",
                DrinkId = 3,
                Drink = _drinks.Find(d => d.Id == 3)
            },
            new Ingredient
            {
                Id = 6,
                Name = "Сахар",
                Description = "Обычный сахар",
                StockQuantity = 10,
                Image = "/Images/sugar.jpg",
                DrinkId = 3,
                Drink = _drinks.Find(d => d.Id == 3)
            }
        };
    }
    public Task<ResponseData<List<Ingredient>>>
    GetProductListAsync(string? category)
    {
        int? categoryId = null;
        if (!string.IsNullOrEmpty(category))
        {
            categoryId = _drinks.Find(d => d.NormalizedName == category)?.Id;
            if (categoryId == null)
            {
                return Task.FromResult(ResponseData<List<Ingredient>>.Error("Коктейль не найден"));
            }
        }
        List<Ingredient> data;
        lock (SyncRoot)
        {
            data = _ingredients.Where(i => categoryId == null || i.DrinkId == categoryId).ToList();
        }
        if (data.Count == 0)
        {
            return Task.FromResult(ResponseData<List<Ingredient>>.Error("Нет ингредиентов в выбранной категории"));
        }
        return Task.FromResult(ResponseData<List<Ingredient>>.OK(data));
    }
    public Task<ResponseData<Ingredient>>
    GetProductByIdAsync(int id)
    {
        lock (SyncRoot)
        {
            var ingredient = _ingredients.Find(i => i.Id == id);
            if (ingredient == null)
            {
                return Task.FromResult(ResponseData<Ingredient>.Error("Ингредиент не найден"));
            }
            return Task.FromResult(ResponseData<Ingredient>.OK(ingredient));
        }
    }

    public Task UpdateProductAsync(
     int id, Ingredient product, IFormFile? formFile)
    {
        var drink = _drinks.Find(d => d.Id == product.DrinkId);

        if (drink == null) throw new ArgumentException("Коктейль не найден");
        lock (SyncRoot)
        {
            var index = _ingredients.FindIndex(i => i.Id == id);
            if (index == -1) throw new KeyNotFoundException("Ингредиент не найден");
            product.Id = id;
            product.Drink = drink;
            _ingredients[index] = product;
        }
        return Task.CompletedTask;
    }
    public Task DeleteProductAsync(int id)
    {
        lock (SyncRoot)
        {
            _ingredients.RemoveAll(i => i.Id == id);
        }
        return Task.CompletedTask;
    }
    public Task<ResponseData<Ingredient>>
    CreateProductAsync(Ingredient product, IFormFile? formFile)
    {
        var drink = _drinks.Find(d => d.Id == product.DrinkId);
        if (drink == null)
        {
            return Task.FromResult(ResponseData<Ingredient>.Error("Коктейль не найден"));
        }
        lock (SyncRoot)
        {
            product.Id = _ingredients.Count == 0 ? 1 : _ingredients.Max(i => i.Id) + 1;
            product.Drink = drink;
            _ingredients.Add(product);
        }
        return Task.FromResult(ResponseData<Ingredient>.OK(product));
    }
}