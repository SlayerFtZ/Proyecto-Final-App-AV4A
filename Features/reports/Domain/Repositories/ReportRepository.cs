using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.reports.Domain.Entities;

namespace AppFinalAv4A.Features.reports.Domain.Repositories;

/// <summary>Reportes del backend (/api/reportes): todos se basan en consultas con JOIN.</summary>
public interface IReportRepository
{
    Task<IReadOnlyList<CategoryTotal>> GetTotalsByCategoryAsync(CancellationToken ct = default);

    Task<IReadOnlyList<SupplierLowStockGroup>> GetLowStockBySupplierAsync(CancellationToken ct = default);

    Task<IReadOnlyList<SaleReportGroup>> GetSaleDetailsAsync(DateOnly from, DateOnly to, CancellationToken ct = default);

    Task<IReadOnlyList<ProductDetailItem>> GetProductDetailsAsync(CancellationToken ct = default);

    // PDF de cada reporte (el de productos con categoría y proveedor no tiene versión PDF en el backend).
    Task<DownloadedFile> GetTotalsByCategoryPdfAsync(CancellationToken ct = default);
    Task<DownloadedFile> GetLowStockBySupplierPdfAsync(CancellationToken ct = default);
    Task<DownloadedFile> GetSaleDetailsPdfAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
}
