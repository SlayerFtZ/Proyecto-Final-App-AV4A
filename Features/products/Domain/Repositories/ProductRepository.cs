using AppFinalAv4A.Core.Data;
using AppFinalAv4A.Features.products.Domain.Entities;

namespace AppFinalAv4A.Features.products.Domain.Repositories;

public interface IProductRepository : ICrudRepository<Product, ProductInput>
{
    /// <summary>
    /// Envía las filas válidas en lotes a POST /api/productos/lote.
    /// Reporta el avance con <paramref name="progress"/> y se detiene con <paramref name="ct"/>.
    /// </summary>
    Task<ImportResult> ImportAsync(
        IReadOnlyList<ImportRow> rows,
        IProgress<ImportProgress> progress,
        CancellationToken ct);
}
