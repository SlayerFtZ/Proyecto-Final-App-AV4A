using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Ui;

namespace AppFinalAv4A.Features.products.Domain.Entities;

/// <summary>Producto perecedero: su dato propio es la fecha de caducidad.</summary>
public sealed class PerishableProduct : Product
{
    public PerishableProduct(ProductData data, DateOnly expirationDate) : base(data)
        => ExpirationDate = expirationDate;

    public DateOnly ExpirationDate { get; }

    public int DaysToExpire => ExpirationDate.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;

    public override ProductType Type => ProductType.Perishable;

    public override string Icon => Icons.Perishable;

    protected override string BuildExtraInfo(ILocalizationService loc)
        => DaysToExpire < 0
            ? string.Format(loc.GetString("Expired on {0}"), ExpirationDate.ToString("dd/MM/yyyy"))
            : string.Format(loc.GetString("Expires {0}"), ExpirationDate.ToString("dd/MM/yyyy"));

    // Un perecedero vencido o por vencer (≤ 2 días) también cuenta como stock en riesgo.
    public override StockStatus StockStatus =>
        DaysToExpire <= 2 && Stock > 0 ? StockStatus.Low : base.StockStatus;
}

/// <summary>Producto electrónico: su dato propio son los meses de garantía.</summary>
public sealed class ElectronicProduct : Product
{
    private int _warrantyMonths;

    public ElectronicProduct(ProductData data, int warrantyMonths) : base(data)
        => WarrantyMonths = warrantyMonths;

    public int WarrantyMonths
    {
        get => _warrantyMonths;
        private set => _warrantyMonths = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(WarrantyMonths));
    }

    public override ProductType Type => ProductType.Electronic;

    public override string Icon => Icons.Electronic;

    protected override string BuildExtraInfo(ILocalizationService loc)
        => WarrantyMonths == 0
            ? loc.GetString("No warranty")
            : string.Format(loc.GetPluralString("{0} month warranty", "{0} months warranty", WarrantyMonths), WarrantyMonths);
}

/// <summary>Ropa: su dato propio es la talla.</summary>
public sealed class ClothingProduct : Product
{
    private string _size = string.Empty;

    public ClothingProduct(ProductData data, string size) : base(data)
        => Size = size;

    public string Size
    {
        get => _size;
        private set => _size = string.IsNullOrWhiteSpace(value) || value.Trim().Length > 10
            ? throw new ArgumentException("La talla es obligatoria (máx. 10 caracteres).", nameof(Size))
            : value.Trim().ToUpperInvariant();
    }

    public override ProductType Type => ProductType.Clothing;

    public override string Icon => Icons.Clothing;

    protected override string BuildExtraInfo(ILocalizationService loc)
        => string.Format(loc.GetString("Size {0}"), Size);

    public override bool Matches(string query)
        => base.Matches(query) || Size.Equals(query, StringComparison.OrdinalIgnoreCase);
}
