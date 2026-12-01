using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.products.Domain.Entities;
using AppFinalAv4A.Features.scanner.Domain.Entities;
using AppFinalAv4A.Features.scanner.Domain.Repositories;
using AppFinalAv4A.Features.scanner.Infrastructure.Models;

namespace AppFinalAv4A.Features.scanner.Infrastructure.Repositories;

public sealed class ScannerRepositoryImpl : IScannerRepository
{
    // La IA de visión tarda más que una consulta normal.
    static readonly TimeSpan AnalysisTimeout = TimeSpan.FromSeconds(60);

    readonly IApiClient _api;

    public ScannerRepositoryImpl(IApiClient api) => _api = api;

    public async Task<ProductSuggestion> AnalyzePhotoAsync(PhotoFile photo, CancellationToken ct = default)
    {
        var model = await _api
            .PostFileAsync<ProductSuggestionModel>(
                "api/scanner/analizar-foto", "foto", photo.FileName, photo.ContentType, photo.Bytes,
                AnalysisTimeout, ct)
            .ConfigureAwait(false);

        return new ProductSuggestion(
            Clean(model.SuggestedName),
            Clean(model.SuggestedCategory),
            model.SuggestedCategoryId,
            ParseType(model.ProductType),
            Clean(model.Description));
    }

    static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    /// <summary>El backend ya normaliza el tipo; si llega algo inesperado se ignora.</summary>
    static ProductType? ParseType(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;
        try { return ProductTypeExtensions.FromApiValue(value); }
        catch (ArgumentException) { return null; }
    }
}
