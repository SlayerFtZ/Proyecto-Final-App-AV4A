using AppFinalAv4A.Features.scanner.Domain.Entities;

namespace AppFinalAv4A.Features.scanner.Domain.Repositories;

/// <summary>Análisis de fotos de productos con IA de visión del backend (/api/scanner).</summary>
public interface IScannerRepository
{
    /// <summary>POST /api/scanner/analizar-foto: sugiere nombre, categoría, tipo y descripción.</summary>
    Task<ProductSuggestion> AnalyzePhotoAsync(PhotoFile photo, CancellationToken ct = default);
}
