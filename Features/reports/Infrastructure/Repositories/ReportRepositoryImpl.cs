using System.Globalization;
using System.Text.RegularExpressions;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.reports.Domain.Entities;
using AppFinalAv4A.Features.reports.Domain.Repositories;
using AppFinalAv4A.Features.reports.Infrastructure.Models;

namespace AppFinalAv4A.Features.reports.Infrastructure.Repositories;

public sealed class ReportRepositoryImpl : IReportRepository
{
    const string Base = "api/reportes";

    // Generar un PDF grande (hasta 5000 filas) tarda más que una consulta normal.
    static readonly TimeSpan PdfTimeout = TimeSpan.FromSeconds(60);
    readonly IApiClient _api;

    public ReportRepositoryImpl(IApiClient api) => _api = api;

    public async Task<IReadOnlyList<CategoryTotal>> GetTotalsByCategoryAsync(CancellationToken ct = default)
    {
        var rows = await _api.GetAsync<List<TotalByCategoryModel>>($"{Base}/total-por-categoria", ct).ConfigureAwait(false);
        var max = rows.Count == 0 ? 0 : rows.Max(r => r.TotalVendido);

        // Share: proporción respecto a la categoría que más vendió (para la barra).
        return rows.Select(r => new CategoryTotal(
                r.IdCategoria, r.Categoria, r.UnidadesVendidas, r.TotalVendido,
                max > 0 ? (double)(r.TotalVendido / max) : 0))
            .ToList();
    }

    public async Task<IReadOnlyList<SupplierLowStockGroup>> GetLowStockBySupplierAsync(CancellationToken ct = default)
    {
        var rows = await _api.GetAsync<List<LowStockBySupplierModel>>($"{Base}/stock-bajo-por-proveedor?page=0&size=500", ct)
            .ConfigureAwait(false);

        return rows
            .GroupBy(r => new { r.IdProveedor, r.ProveedorNombre, r.Telefono, r.Correo })
            .Select(g => new SupplierLowStockGroup(
                g.Key.ProveedorNombre,
                string.Join(" · ", new[] { g.Key.Telefono, g.Key.Correo }.Where(s => !string.IsNullOrWhiteSpace(s))),
                g.Select(r => new LowStockItem(r.IdProducto, r.CodigoBarras, r.ProductoNombre, r.Stock, r.StockMinimo, r.Tipo))))
            .ToList();
    }

    public async Task<IReadOnlyList<SaleReportGroup>> GetSaleDetailsAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var url = $"{Base}/ventas-detalle?desde={from:yyyy-MM-dd}&hasta={to:yyyy-MM-dd}&page=0&size=500";
        var rows = await _api.GetAsync<List<SaleDetailModel>>(url, ct).ConfigureAwait(false);

        return rows
            .GroupBy(r => new { r.IdVenta, r.Fecha, r.Total })
            .Select(g => new SaleReportGroup(
                g.Key.IdVenta, ParseDate(g.Key.Fecha), g.Key.Total,
                g.Select(r => new SaleDetailItem(r.IdProducto, r.ProductoNombre, r.CodigoBarras, r.Cantidad, r.PrecioUnitario))))
            .OrderByDescending(g => g.Date)
            .ToList();
    }

    public async Task<IReadOnlyList<ProductDetailItem>> GetProductDetailsAsync(CancellationToken ct = default)
    {
        var rows = await _api.GetAsync<List<ProductDetailModel>>($"{Base}/productos-detalle?page=0&size=500", ct)
            .ConfigureAwait(false);

        return rows.Select(r => new ProductDetailItem(
                r.IdProducto, r.CodigoBarras, r.Nombre, r.Precio, r.Stock, r.StockMinimo,
                r.Tipo, r.CategoriaNombre, r.ProveedorNombre))
            .ToList();
    }

    public Task<DownloadedFile> GetTotalsByCategoryPdfAsync(CancellationToken ct = default)
        => _api.GetFileAsync($"{Base}/total-por-categoria/pdf", PdfTimeout, ct);

    public Task<DownloadedFile> GetLowStockBySupplierPdfAsync(CancellationToken ct = default)
        => _api.GetFileAsync($"{Base}/stock-bajo-por-proveedor/pdf", PdfTimeout, ct);

    public Task<DownloadedFile> GetSaleDetailsPdfAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
        => _api.GetFileAsync($"{Base}/ventas-detalle/pdf?desde={from:yyyy-MM-dd}&hasta={to:yyyy-MM-dd}", PdfTimeout, ct);

    /// <summary>LocalDateTime de Java → DateTime (recorta a 7 decimales).</summary>
    static DateTime ParseDate(string text)
    {
        var trimmed = Regex.Replace(text ?? string.Empty, @"(\.\d{7})\d+", "$1");
        return DateTime.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : DateTime.MinValue;
    }
}
