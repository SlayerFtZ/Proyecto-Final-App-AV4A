using AppFinalAv4A.Features.products.Domain.Entities;

namespace AppFinalAv4A.Features.scanner.Domain.Entities;

/// <summary>Foto lista para enviar al backend (ya reducida y en JPEG).</summary>
public sealed record PhotoFile(byte[] Bytes, string FileName, string ContentType);

/// <summary>
/// Sugerencia de la IA de visión para un producto (POST /api/scanner/analizar-foto).
/// Cada campo es null cuando la IA no pudo determinarlo.
/// </summary>
public sealed record ProductSuggestion(
    string? Name,
    string? CategoryName,
    int? CategoryId,
    ProductType? Type,
    string? Description)
{
    /// <summary>Hay al menos un dato útil para llenar el formulario.</summary>
    public bool HasData => Name is not null || CategoryId is not null || Type is not null || Description is not null;
}
