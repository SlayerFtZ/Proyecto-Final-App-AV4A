using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Ui;

namespace AppFinalAv4A.Features.home.Domain.Entities;

/// <summary>Producto sin existencias (stock = 0). Siempre crítico.</summary>
public sealed class OutOfStockAlert : AlertItem
{
    private int _minimumStock;

    public OutOfStockAlert(int productId, string productName, int minimumStock)
        : base(productId, productName)
    {
        MinimumStock = minimumStock;
    }

    /// <summary>Dato propio: el stock mínimo configurado.</summary>
    public int MinimumStock
    {
        get => _minimumStock;
        private set => _minimumStock = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(MinimumStock));
    }

    public override AlertSeverity Severity => AlertSeverity.Critical;

    public override string Icon => Icons.OutOfStock;

    // Sin stock es lo más urgente: va antes que cualquier otra alerta crítica.
    public override int Priority => -1;

    protected override string BuildDetail(ILocalizationService loc)
        => string.Format(loc.GetString("Out of stock · minimum {0}"), MinimumStock);
}

/// <summary>Producto con stock por debajo o igual al mínimo (pero mayor a 0). Aviso.</summary>
public sealed class LowStockAlert : AlertItem
{
    private int _stock;
    private int _minimumStock;

    public LowStockAlert(int productId, string productName, int stock, int minimumStock)
        : base(productId, productName)
    {
        Stock = stock;
        MinimumStock = minimumStock;
    }

    /// <summary>Datos propios: existencias actuales y mínimo.</summary>
    public int Stock
    {
        get => _stock;
        private set => _stock = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(Stock), "Para stock 0 usa OutOfStockAlert.");
    }

    public int MinimumStock
    {
        get => _minimumStock;
        private set => _minimumStock = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(MinimumStock));
    }

    /// <summary>Unidades que faltan para llegar al mínimo.</summary>
    public int Missing => Math.Max(0, MinimumStock - Stock);

    public override AlertSeverity Severity => AlertSeverity.Warning;

    public override string Icon => Icons.LowStock;

    protected override string BuildDetail(ILocalizationService loc)
        => string.Format(loc.GetString("Stock: {0} · minimum {1}"), Stock, MinimumStock);
}

/// <summary>Producto perecedero vencido o por caducar (≤ 7 días).</summary>
public sealed class ExpiryAlert : AlertItem
{
    private readonly DateOnly _today;

    public ExpiryAlert(int productId, string productName, DateOnly expirationDate, DateOnly today)
        : base(productId, productName)
    {
        ExpirationDate = expirationDate;
        _today = today;
    }

    /// <summary>Dato propio: fecha de caducidad.</summary>
    public DateOnly ExpirationDate { get; }

    /// <summary>Días restantes (negativo si ya venció).</summary>
    public int DaysLeft => ExpirationDate.DayNumber - _today.DayNumber;

    public bool IsExpired => DaysLeft < 0;

    // Vencido o caduca en 0–2 días: crítico. 3–7 días: aviso (misma regla que el backend).
    public override AlertSeverity Severity => DaysLeft <= 2 ? AlertSeverity.Critical : AlertSeverity.Warning;

    public override string Icon => IsExpired ? Icons.Expired : Icons.Expiring;

    // Entre las del mismo nivel, la que vence antes va primero.
    public override int Priority => base.Priority + Math.Clamp(DaysLeft, -5, 7) + 5;

    protected override string BuildDetail(ILocalizationService loc)
    {
        if (IsExpired)
        {
            var days = -DaysLeft;
            return string.Format(loc.GetPluralString("Expired {0} day ago", "Expired {0} days ago", days), days);
        }

        if (DaysLeft == 0)
            return loc.GetString("Expires today");

        return string.Format(loc.GetPluralString("Expires in {0} day", "Expires in {0} days", DaysLeft), DaysLeft);
    }
}
