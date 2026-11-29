namespace AppFinalAv4A.Features.products.Domain.Entities;

public enum ProductType
{
    Perishable,
    Electronic,
    Clothing
}

public enum StockStatus
{
    Ok,
    Low,
    Out
}

public static class ProductTypeExtensions
{
    /// <summary>Valor que usa la API / base de datos (columna Tipo).</summary>
    public static string ToApiValue(this ProductType type) => type switch
    {
        ProductType.Perishable => "Perecedero",
        ProductType.Electronic => "Electronico",
        ProductType.Clothing => "Ropa",
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

    public static ProductType FromApiValue(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "perecedero" => ProductType.Perishable,
        "electronico" or "electrónico" => ProductType.Electronic,
        "ropa" => ProductType.Clothing,
        _ => throw new ArgumentException($"Tipo de producto inválido: '{value}'. Usa Perecedero, Electronico o Ropa.")
    };
}
