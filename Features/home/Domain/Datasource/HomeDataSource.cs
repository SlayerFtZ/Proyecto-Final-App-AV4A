using AppFinalAv4A.Features.home.Domain.Entities;

namespace AppFinalAv4A.Features.home.Domain.Datasource;

public interface IHomeDataSource
{
    /// <summary>GET /api/resumen/datos del usuario autenticado.</summary>
    Task<DaySummary> GetDaySummaryAsync(CancellationToken ct = default);
}
