namespace AppFinalAv4A.Core.Data;

/// <summary>
/// Operaciones CRUD de un recurso de la API.
/// TEntity: entidad de dominio. TInput: datos que captura el formulario.
/// </summary>
public interface ICrudRepository<TEntity, in TInput>
    where TEntity : class, ICatalogItem
{
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);

    Task<TEntity> GetByIdAsync(int id, CancellationToken ct = default);

    Task<TEntity> CreateAsync(TInput input, CancellationToken ct = default);

    Task<TEntity> UpdateAsync(int id, TInput input, CancellationToken ct = default);

    Task DeleteAsync(int id, CancellationToken ct = default);
}
