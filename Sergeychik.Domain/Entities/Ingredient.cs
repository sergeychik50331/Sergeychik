using System;
using System.Collections.Generic;
using System.Text;

namespace Sergeychik.Domain.Entities;

public class Ingredient
{
    // Уникальный идентификатор ингредиента
    public int Id { get; set; }
    // Название ингредиента
    public string Name { get; set; } = string.Empty;
    // Описание ингредиента
    public string Description { get; set; } = string.Empty;
    // Количество запаса ингредиента на складе
    public decimal StockQuantity { get; set; }
    // Путь к файлу изображения ингредиента
    public string? Image { get; set; }
    // Идентификатор коктейля
    public int DrinkId { get; set; }

    // Навигационное свойство
    public Drink? Drink { get; set; }
}