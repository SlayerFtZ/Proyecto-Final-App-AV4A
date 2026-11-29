using AppFinalAv4A.Core.Data;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.products.Domain.Entities;
using AppFinalAv4A.Features.products.Domain.Repositories;
using AppFinalAv4A.Features.products.Infrastructure.Models;

namespace AppFinalAv4A.Features.products.Infrastructure.Repositories;

/// <summary>CRUD de /api/productos (clase genérica CrudApiRepository) + importación por lotes.</summary>
public sealed class ProductRepositoryImpl
    : CrudApiRepository<Product, ProductModel, ProductInput, ProductRequestModel>, IProductRepository
{
    /// <summary>Filas por petición al importar. Lotes pequeños = avance más fino y cancelación más rápida.</summary>
    const int ImportChunkSize = 10;

    public ProductRepositoryImpl(IApiClient api) : base(api) { }

    protected override string ResourcePath => "api/productos";

    // El backend pagina (20 por defecto): pedimos hasta 500 de una vez.
    protected override string ListPath => "api/productos?page=0&size=500";

    protected override Product ToEntity(ProductModel m)
    {
        var data = new ProductData(m.Id, m.Barcode, m.Name, m.Description, m.Price, m.Stock, m.MinimumStock,
                                   m.CategoryId, m.CategoryName, m.SupplierId, m.SupplierName);

        return Product.Create(ProductTypeExtensions.FromApiValue(m.Type), data,
                              m.ExpirationDate, m.WarrantyMonths, m.Size);
    }

    protected override ProductRequestModel ToRequest(ProductInput input) => new()
    {
        Barcode = input.Barcode.Trim(),
        Name = input.Name.Trim(),
        Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim(),
        Price = input.Price,
        Stock = input.Stock,
        MinimumStock = input.MinimumStock,
        Type = input.Type.ToApiValue(),
        // Solo se envía el dato propio del tipo.
        ExpirationDate = input.Type == ProductType.Perishable ? input.ExpirationDate : null,
        WarrantyMonths = input.Type == ProductType.Electronic ? input.WarrantyMonths : null,
        Size = input.Type == ProductType.Clothing ? input.Size?.Trim() : null,
        CategoryId = input.CategoryId,
        SupplierId = input.SupplierId
    };

    public async Task<ImportResult> ImportAsync(
        IReadOnlyList<ImportRow> rows, IProgress<ImportProgress> progress, CancellationToken ct)
    {
        var errors = new List<ImportRowError>();
        var total = rows.Count;
        var inserted = 0;

        // Las filas que ya venían con error del CSV cuentan como procesadas.
        foreach (var bad in rows.Where(r => r.Input is null))
            errors.Add(new ImportRowError(bad.Row, bad.Barcode, bad.Error ?? "Fila inválida"));

        var processed = errors.Count;
        progress.Report(new ImportProgress(processed, total, inserted, errors.Count));

        var valid = rows.Where(r => r.Input is not null).ToList();

        try
        {
            foreach (var chunk in valid.Chunk(ImportChunkSize))
            {
                // Punto de cancelación entre lotes (además, HttpClient aborta la petición en curso).
                ct.ThrowIfCancellationRequested();

                var request = new BatchRequestModel { Products = chunk.Select(r => ToRequest(r.Input!)).ToList() };

                try
                {
                    var response = await Api
                        .PostAsync<BatchRequestModel, BatchResponseModel>("api/productos/lote", request, ct: ct)
                        .ConfigureAwait(false);

                    inserted += response.Inserted;

                    // "row" del backend es 1-based dentro del lote → fila real del archivo.
                    foreach (var e in response.Errors)
                    {
                        var source = e.Row >= 1 && e.Row <= chunk.Length ? chunk[e.Row - 1] : null;
                        errors.Add(new ImportRowError(source?.Row ?? 0, e.Barcode ?? source?.Barcode, e.Message));
                    }
                }
                catch (ApiException ex) when (!ex.IsUnauthorized)
                {
                    // El lote completo falló (p. ej. sin conexión): se marcan sus filas y se sigue.
                    errors.AddRange(chunk.Select(r => new ImportRowError(r.Row, r.Barcode, ex.Message)));
                }

                processed += chunk.Length;
                progress.Report(new ImportProgress(processed, total, inserted, errors.Count));
            }
        }
        catch (OperationCanceledException)
        {
            return new ImportResult(total, processed, inserted, Sorted(errors), WasCancelled: true);
        }

        return new ImportResult(total, processed, inserted, Sorted(errors), WasCancelled: false);
    }

    static IReadOnlyList<ImportRowError> Sorted(List<ImportRowError> errors)
        => errors.OrderBy(e => e.Row).ToList();
}
