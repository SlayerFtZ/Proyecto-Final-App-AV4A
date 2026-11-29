using System.Globalization;

namespace AppFinalAv4A.Features.reports.Domain.Entities;

static class Money
{
    static readonly CultureInfo Culture = new("es-MX");
    public static string Format(decimal value) => value.ToString("C2", Culture);
}

/// <summary>Reporte 1 · Total vendido por categoría (Categorias ⋈ Productos ⋈ DetalleVenta, GROUP BY).</summary>
public sealed record CategoryTotal(int CategoryId, string Category, long UnitsSold, decimal TotalSold, double Share)
{
    public string TotalText => Money.Format(TotalSold);
}

/// <summary>Reporte 2 · Producto con stock bajo (Productos ⋈ Proveedores).</summary>
public sealed record LowStockItem(int ProductId, string Barcode, string ProductName, int Stock, int MinimumStock, string Type)
{
    public bool IsOut => Stock == 0;
    public int Missing => Math.Max(0, MinimumStock - Stock);
}

/// <summary>Grupo de la lista agrupada: un proveedor con sus productos en stock bajo.</summary>
public sealed class SupplierLowStockGroup : List<LowStockItem>
{
    public SupplierLowStockGroup(string supplierName, string? contact, IEnumerable<LowStockItem> items) : base(items)
    {
        SupplierName = supplierName;
        Contact = contact ?? string.Empty;
    }

    public string SupplierName { get; }
    public string Contact { get; }
    public bool HasContact => Contact.Length > 0;
    public int ProductCount => Count;
}

/// <summary>Reporte 3 · Renglón de venta (Ventas ⋈ DetalleVenta ⋈ Productos).</summary>
public sealed record SaleDetailItem(int ProductId, string ProductName, string Barcode, int Quantity, decimal UnitPrice)
{
    public decimal Subtotal => UnitPrice * Quantity;
    public string SubtotalText => Money.Format(Subtotal);
    public string UnitPriceText => Money.Format(UnitPrice);
}

/// <summary>Grupo de la lista agrupada: una venta con sus renglones.</summary>
public sealed class SaleReportGroup : List<SaleDetailItem>
{
    public SaleReportGroup(int saleId, DateTime date, decimal total, IEnumerable<SaleDetailItem> items) : base(items)
    {
        SaleId = saleId;
        Date = date;
        Total = total;
    }

    public int SaleId { get; }
    public DateTime Date { get; }
    public decimal Total { get; }
    public string Folio => $"#{SaleId}";
    public string DateText => Date.ToString("dd/MM/yyyy HH:mm");
    public string TotalText => Money.Format(Total);
}

/// <summary>Reporte 4 · Producto con su categoría y proveedor (Productos ⋈ Categorias ⋈ Proveedores).</summary>
public sealed record ProductDetailItem(
    int ProductId, string Barcode, string Name, decimal Price, int Stock, int MinimumStock,
    string Type, string CategoryName, string SupplierName)
{
    public string PriceText => Money.Format(Price);
    public string Relations => $"{CategoryName} · {SupplierName}";
    public bool IsLow => Stock <= MinimumStock;
}
