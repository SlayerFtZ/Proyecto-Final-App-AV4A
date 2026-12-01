using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.summary.Domain.Entities;

namespace AppFinalAv4A.Features.summary.Domain.Repositories;

/// <summary>Resumen del día con IA del backend (/api/resumen).</summary>
public interface ISummaryRepository
{
    /// <summary>POST /api/resumen/generar. El backend usa plantilla local si la IA no responde.</summary>
    Task<AiSummary> GenerateAsync(CancellationToken ct = default);

    /// <summary>GET /api/resumen/historial: últimos 10 resúmenes, el más reciente primero.</summary>
    Task<IReadOnlyList<SummaryHistoryItem>> GetHistoryAsync(CancellationToken ct = default);

    /// <summary>GET /api/resumen/pdf: ventas, alertas y más vendidos del día (no llama a la IA).</summary>
    Task<DownloadedFile> GetPdfAsync(CancellationToken ct = default);
}
