using AppFinalAv4A.Features.sales.Domain.Entities;

namespace AppFinalAv4A.Features.sales.Domain.Repositories;

public interface ISaleRepository
{
    /// <summary>Ventas más recientes; si se indica fecha, solo las de ese día.</summary>
    Task<IReadOnlyList<Sale>> GetSalesAsync(DateOnly? date, CancellationToken ct = default);

    Task<Sale> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>Registra la venta y descuenta stock (transacción en el backend).</summary>
    Task<Sale> CreateAsync(IReadOnlyList<SaleItemInput> items, CancellationToken ct = default);
}
