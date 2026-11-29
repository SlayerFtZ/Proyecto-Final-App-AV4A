using System.Globalization;

namespace AppFinalAv4A.Features.sales.Domain.Entities;

/// <summary>Venta registrada (con su detalle).</summary>
public sealed class Sale
{
    static readonly CultureInfo MoneyCulture = new("es-MX");

    public Sale(int id, DateTime date, decimal total, IReadOnlyList<SaleLine> lines)
    {
        Id = id > 0 ? id : throw new ArgumentOutOfRangeException(nameof(id));
        Date = date;
        Total = total >= 0 ? total : throw new ArgumentOutOfRangeException(nameof(total));
        Lines = lines;
    }

    public int Id { get; }
    public DateTime Date { get; }
    public decimal Total { get; }
    public IReadOnlyList<SaleLine> Lines { get; }

    public int UnitsCount => Lines.Sum(l => l.Quantity);
    public string TotalText => Total.ToString("C2", MoneyCulture);
    public string Folio => $"#{Id}";
    public string TimeText => Date.ToString("HH:mm");
    public string DateText => Date.ToString("dd/MM/yyyy HH:mm");
    public bool IsToday => Date.Date == DateTime.Today;

    /// <summary>Productos de la venta en una línea (para la lista).</summary>
    public string Summary => string.Join(", ", Lines.Select(l => $"{l.ProductName} ×{l.Quantity}"));
}

/// <summary>Renglón de la venta (DetalleVenta).</summary>
public sealed record SaleLine(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal Subtotal)
{
    static readonly CultureInfo MoneyCulture = new("es-MX");

    public string UnitPriceText => UnitPrice.ToString("C2", MoneyCulture);
    public string SubtotalText => Subtotal.ToString("C2", MoneyCulture);
}

/// <summary>Producto y cantidad que se mandan al registrar la venta.</summary>
public sealed record SaleItemInput(int ProductId, int Quantity);
