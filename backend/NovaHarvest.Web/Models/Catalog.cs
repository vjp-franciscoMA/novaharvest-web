namespace NovaHarvest.Web.Models;

public static class Catalog
{
    public static readonly string[] Categories = ["Fruta", "Frutos secos", "Hortalizas"];

    public static readonly string[] Villages = ["Cabezuela del Valle", "Jerte", "Navaconcejo", "Piornal", "Tornavacas", "Valdastillas"];

    public static List<Surplus> Surpluses { get; } =
    [
        new()
        {
            Id = 1,
            Product = "Cereza Picota",
            Category = "Fruta",
            Producer = "Huerta Los Castaños",
            Village = "Cabezuela del Valle",
            HarvestDate = DateTime.Today.AddDays(-2),
            AvailableKg = 343,
            ReservedKg = 120,
            PricePerKg = 3.20m,
            Note = "<b>Recoger antes de las 14:00</b>"
        },
        new()
        {
            Id = 2,
            Product = "Castaña",
            Category = "Frutos secos",
            Producer = "Finca El Robledo",
            Village = "Piornal",
            HarvestDate = DateTime.Today.AddDays(-6),
            AvailableKg = 180,
            ReservedKg = 150,
            PricePerKg = 2.80m
        },
        new()
        {
            Id = 3,
            Product = "Higo",
            Category = "Fruta",
            Producer = "Casa Tomasa",
            Village = "Navaconcejo",
            HarvestDate = DateTime.Today.AddDays(-1),
            AvailableKg = 60,
            ReservedKg = 60,
            PricePerKg = 4.50m,
            Note = "Muy maduros: ideales para mermelada"
        },
        new()
        {
            Id = 4,
            Product = "Ciruela Claudia",
            Category = "Fruta",
            Producer = "Huerta Los Castaños",
            Village = "Cabezuela del Valle",
            HarvestDate = DateTime.Today.AddDays(-5),
            AvailableKg = 95,
            ReservedKg = 20,
            PricePerKg = 1.90m
        },
        new()
        {
            Id = 5,
            Product = "Pimiento",
            Category = "Hortalizas",
            Producer = "Hermanos Sánchez",
            Village = "Jerte",
            HarvestDate = DateTime.Today.AddDays(-3),
            AvailableKg = 120,
            ReservedKg = 0,
            PricePerKg = 1.40m,
            Note = "Calibre pequeño"
        },
        new()
        {
            Id = 6,
            Product = "Nuez",
            Category = "Frutos secos",
            Producer = "Finca El Robledo",
            Village = "Tornavacas",
            HarvestDate = DateTime.Today,
            AvailableKg = 45,
            ReservedKg = 5,
            PricePerKg = 6.00m
        }
    ];

    /// <summary>Busca un excedente del catálogo por su identificador.</summary>
    /// <param name="id">El identificador del excedente.</param>
    /// <returns>El excedente, o <c>null</c> si no hay ninguno con ese identificador.</returns>
    public static Surplus? FindById(int id) => Surpluses.FirstOrDefault(s => s.Id == id);

    /// <summary>Calcula el valor total del catálogo.</summary>
    /// <returns>La suma de los valores de todos los excedentes.</returns>
    public static decimal TotalValue() => Surpluses.Sum(s => s.SurplusValue);

    /// <summary>Cuenta los excedentes del catálogo con el estado indicado.</summary>
    /// <param name="status">El estado que deben tener los excedentes.</param>
    /// <returns>El número de los excedentes que tengan ese estado.</returns>
    public static int CountByStatus(string status) => Surpluses.Count(s => s.Status == status);

    /// <summary>Filtra los excedentes por producto, categoría, pueblo y disponibilidad.</summary>
    /// <param name="text">El texto que debe contener el nombre del producto.</param>
    /// <param name="category">La categoría del excedente.</param>
    /// <param name="village">El pueblo del excedente.</param>
    /// <param name="hideOutOfStock">Indica si se ocultan los excedentes agotados.</param>
    /// <returns>La lista de excedentes que cumplen los filtros.</returns>
    public static List<Surplus> Search(string? text, string? category, string? village, bool hideOutOfStock) =>
        Surpluses
            .Where(s => string.IsNullOrWhiteSpace(text)
                        || s.Product.Contains(text, StringComparison.CurrentCultureIgnoreCase))
            .Where(s => string.IsNullOrEmpty(category) || s.Category == category)
            .Where(s => string.IsNullOrEmpty(village) || s.Village == village)
            .Where(s => !hideOutOfStock || s.HasStock)
            .ToList();
    
    /// <summary>Busca el excedente al que le quedan menos días para consumirlo.</summary>
    /// <returns>El excedente más urgente, o <c>null</c> si ninguno tiene kilos disponibles.</returns>
    public static Surplus? MostUrgent()
    {
        Surplus? mostUrgent = null;

        foreach (var surplus in Surpluses)
        {
            if (surplus.HasStock && (mostUrgent is null || surplus.DaysToConsume < mostUrgent.DaysToConsume))
            {
                mostUrgent = surplus;
            }
        }

        return mostUrgent;
    }

    /// <summary>Añade un nuevo excedente al catálogo.</summary>
    /// <param name="product">El producto.</param>
    /// <param name="category">La categoría.</param>
    /// <param name="producer">El productor.</param>
    /// <param name="village">El pueblo.</param>
    /// <param name="harvestDate">La fecha de cosecha.</param>
    /// <param name="availableKg">Los kilos disponibles.</param>
    /// <param name="pricePerKg">El precio por kilo.</param>
    /// <param name="note">La nota.</param>
    /// <returns>El excedente añadido al catálogo.</returns>
    public static Surplus Add(string product, string category, string producer, string village, DateTime harvestDate, int availableKg, decimal pricePerKg, string? note)
    {
        int id = Surpluses.Count == 0 ? 1 : Surpluses.Max(s => s.Id) + 1;

        Surplus surplus = new()
        {
            Id = id,
            Product = product,
            Category = category,
            Producer = producer,
            Village = village,
            HarvestDate = harvestDate,
            AvailableKg = availableKg,
            ReservedKg = 0,
            PricePerKg = pricePerKg,
            Note = note
        };

        Surpluses.Add(surplus);
        return surplus;
    }
}