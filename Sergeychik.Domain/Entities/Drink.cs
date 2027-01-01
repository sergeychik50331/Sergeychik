using System;
using System.Collections.Generic;
using System.Text;

namespace Sergeychik.Domain.Entities;

public class Drink
{
    // Уникальный идентификатор коктейля
    public int Id { get; set; }

    // Название коктейля
    public string Name { get; set; } = string.Empty;

    // Нормализованное название коктейля
    public string NormalizedName { get; set; } = string.Empty;
}