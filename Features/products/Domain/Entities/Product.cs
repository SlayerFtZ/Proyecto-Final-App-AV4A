using System.Globalization;
using AppFinalAv4A.Core.Data;
using AppFinalAv4A.Core.Localization;

namespace AppFinalAv4A.Features.products.Domain.Entities;

/// <summary>
/// Producto del inventario (clase base abstracta).
/// Campos privados con validación; cada tipo (Perecedero, Electrónico, Ropa)
/// es una clase derivada con su dato propio y su propia descripción (polimorfismo).
/// </summary>
public abstract class Product : ICatalogItem
{
    static readonly CultureInfo MoneyCulture = new("es-MX");

    private string _barcode = string.Empty;
    private string _name = string.Empty;
    private decimal _price;
    private int _stock;
    private int _minimumStock;

    protected Product(ProductData data)
    {
        Id = data.Id;
        Barcode = data.Barcode;
        Name = data.Name;
        Description = string.IsNullOrWhiteSpace(data.Description) ? null : data.Description.Trim();
        Price = data.Price;
        Stock = data.Stock;
        MinimumStock = data.MinimumStock;
        CategoryId = data.CategoryId;
        CategoryName = data.CategoryName;
        SupplierId = data.SupplierId;
        SupplierName = data.SupplierName;
    }

    public int Id { get; }

    public string Barcode
    {
        get => _barcode;
        private set => _barcode = !string.IsNullOrWhiteSpace(value) && value.Trim().All(char.IsDigit)
            ? value.Trim()
            : throw new ArgumentException("El código de barras debe tener solo dígitos.", nameof(Barcode));
    }

    public string Name
    {
        get => _name;
        private set => _name = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("El nombre es obligatorio.", nameof(Name))
            : value.Trim();
    }

    public string? Description { get; }

    public decimal Price
    {
        get => _price;
        private set => _price = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(Price), "El precio debe ser mayor a 0.");
    }

    public int Stock
    {
        get => _stock;
        private set => _stock = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(Stock), "El stock no puede ser negativo.");
    }

    public int MinimumStock
    {
        get => _minimumStock;
        private set => _minimumStock = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(MinimumStock), "El stock mínimo no puede ser negativo.");
    }

    public int CategoryId { get; }
    public string CategoryName { get; }
    public int SupplierId { get; }
    public string SupplierName { get; }

    // ── Miembros que define cada tipo ────────────────────────────────────────

    public abstract ProductType Type { get; }

    /// <summary>Glifo de Material Symbols.</summary>
    public abstract string Icon { get; }

    /// <summary>Dato propio del tipo, ya traducido (caducidad, garantía o talla).</summary>
    public string ExtraInfo => BuildExtraInfo(LocalizationService.Instance);

    protected abstract string BuildExtraInfo(ILocalizationService loc);

    /// <summary>Nombre del tipo traducido.</summary>
    public virtual string TypeLabel => LocalizationService.Instance.GetString(Type switch
    {
        ProductType.Perishable => "Perishable",
        ProductType.Electronic => "Electronic",
        _ => "Clothing"
    });

    // ── Calculados ───────────────────────────────────────────────────────────

    public string PriceText => Price.ToString("C2", MoneyCulture);

    public string Subtitle => $"{CategoryName} · {PriceText}";

    public virtual StockStatus StockStatus =>
        Stock == 0 ? StockStatus.Out : Stock <= MinimumStock ? StockStatus.Low : StockStatus.Ok;

    public string DisplayName => Name;

    public virtual bool Matches(string query)
        => Name.Contains(query, StringComparison.CurrentCultureIgnoreCase)
           || Barcode.Contains(query, StringComparison.OrdinalIgnoreCase)
           || CategoryName.Contains(query, StringComparison.CurrentCultureIgnoreCase)
           || SupplierName.Contains(query, StringComparison.CurrentCultureIgnoreCase);

    /// <summary>Crea la clase derivada correcta según el tipo (fábrica).</summary>
    public static Product Create(ProductType type, ProductData data,
                                 DateOnly? expirationDate, int? warrantyMonths, string? size) => type switch
    {
        ProductType.Perishable => new PerishableProduct(data,
            expirationDate ?? throw new ArgumentException("Falta la fecha de caducidad.")),
        ProductType.Electronic => new ElectronicProduct(data,
            warrantyMonths ?? throw new ArgumentException("Faltan los meses de garantía.")),
        ProductType.Clothing => new ClothingProduct(data,
            string.IsNullOrWhiteSpace(size) ? throw new ArgumentException("Falta la talla.") : size),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}

/// <summary>Datos comunes a todos los productos (para construirlos).</summary>
public sealed record ProductData(
    int Id, string Barcode, string Name, string? Description,
    decimal Price, int Stock, int MinimumStock,
    int CategoryId, string CategoryName, int SupplierId, string SupplierName);
