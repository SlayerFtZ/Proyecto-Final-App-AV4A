using System.Globalization;
using System.Text.RegularExpressions;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.sales.Domain.Entities;
using AppFinalAv4A.Features.sales.Domain.Repositories;
using AppFinalAv4A.Features.sales.Infrastructure.Models;

namespace AppFinalAv4A.Features.sales.Infrastructure.Repositories;

public sealed class SaleRepositoryImpl : ISaleRepository
{
    const string Path = "api/ventas";
    readonly IApiClient _api;

    public SaleRepositoryImpl(IApiClient api) => _api = api;

    public async Task<IReadOnlyList<Sale>> GetSalesAsync(DateOnly? date, CancellationToken ct = default)
    {
        var query = date is { } d ? $"?fecha={d:yyyy-MM-dd}&page=0&size=200" : "?page=0&size=200";
        var models = await _api.GetAsync<List<SaleModel>>(Path + query, ct).ConfigureAwait(false);
        return models.Select(ToEntity).ToList();
    }

    public async Task<Sale> GetByIdAsync(int id, CancellationToken ct = default)
        => ToEntity(await _api.GetAsync<SaleModel>($"{Path}/{id}", ct).ConfigureAwait(false));

    public Task<DownloadedFile> GetTicketPdfAsync(int id, CancellationToken ct = default)
        => _api.GetFileAsync($"{Path}/{id}/ticket", TimeSpan.FromSeconds(60), ct);

    public async Task<Sale> CreateAsync(IReadOnlyList<SaleItemInput> items, CancellationToken ct = default)
    {
        var request = new SaleRequestModel
        {
            Items = items.Select(i => new SaleItemRequestModel { ProductId = i.ProductId, Quantity = i.Quantity }).ToList()
        };
        var model = await _api.PostAsync<SaleRequestModel, SaleModel>(Path, request, ct: ct).ConfigureAwait(false);
        return ToEntity(model);
    }

    static Sale ToEntity(SaleModel m) => new(
        m.Id,
        ParseDate(m.Fecha),
        m.Total,
        m.Items.Select(i => new SaleLine(i.ProductId, i.ProductName, i.Quantity, i.UnitPrice, i.Subtotal)).ToList());

    /// <summary>"2026-11-27T01:50:12.123456789" → DateTime (recorta a 7 decimales).</summary>
    static DateTime ParseDate(string text)
    {
        var trimmed = Regex.Replace(text ?? string.Empty, @"(\.\d{7})\d+", "$1");
        return DateTime.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : DateTime.MinValue;
    }
}
