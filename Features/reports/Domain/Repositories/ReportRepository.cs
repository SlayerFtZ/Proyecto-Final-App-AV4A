using AppFinalAv4A.Features.reports.Domain.Entities;

namespace AppFinalAv4A.Features.reports.Domain.Repositories;

/// <summary>Reportes del backend (/api/reportes): todos se basan en consultas con JOIN.</summary>
public interface IReportRepository
{
    Task<IReadOnlyList<CategoryTotal>> GetTotalsByCategoryAsync(CancellationToken ct = default);

    Task<IReadOnlyList<SupplierLowStockGroup>> GetLowStockBySupplierAsync(CancellationToken ct = default);

    Task<IReadOnlyList<SaleReportGroup>> GetSaleDetailsAsync(DateOnly from, DateOnly to, CancellationToken ct = default);

    Task<IReadOnlyList<ProductDetailItem>> GetProductDetailsAsync(CancellationToken ct = default);
}
