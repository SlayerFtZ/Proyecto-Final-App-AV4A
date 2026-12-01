using System.Globalization;
using System.Text.RegularExpressions;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.summary.Domain.Entities;
using AppFinalAv4A.Features.summary.Domain.Repositories;
using AppFinalAv4A.Features.summary.Infrastructure.Models;

namespace AppFinalAv4A.Features.summary.Infrastructure.Repositories;

public sealed class SummaryRepositoryImpl : ISummaryRepository
{
    const string Base = "api/resumen";

    readonly IApiClient _api;

    public SummaryRepositoryImpl(IApiClient api) => _api = api;

    public async Task<AiSummary> GenerateAsync(CancellationToken ct = default)
    {
        var response = await _api
            .PostAsync<EmptyRequest, GeneratedSummaryModel>($"{Base}/generar", new EmptyRequest(), ct: ct)
            .ConfigureAwait(false);

        var origin = string.Equals(response.Origin, "IA", StringComparison.OrdinalIgnoreCase)
            ? SummaryOrigin.Ai
            : SummaryOrigin.Local;

        return new AiSummary(ParseDate(response.GeneratedAt), origin, response.Text ?? string.Empty);
    }

    public async Task<IReadOnlyList<SummaryHistoryItem>> GetHistoryAsync(CancellationToken ct = default)
    {
        var rows = await _api.GetAsync<List<SummaryHistoryModel>>($"{Base}/historial", ct).ConfigureAwait(false);

        return rows
            .Select(r => new SummaryHistoryItem(r.Id, ParseDate(r.Fecha), r.Text))
            .ToList();
    }

    public Task<DownloadedFile> GetPdfAsync(CancellationToken ct = default)
        => _api.GetFileAsync($"{Base}/pdf", TimeSpan.FromSeconds(60), ct);

    /// <summary>LocalDateTime de Java → DateTime (recorta a 7 decimales).</summary>
    static DateTime ParseDate(string text)
    {
        var trimmed = Regex.Replace(text ?? string.Empty, @"(\.\d{7})\d+", "$1");
        return DateTime.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : DateTime.MinValue;
    }
}
