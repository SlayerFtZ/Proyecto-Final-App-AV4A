using AppFinalAv4A.Core.Network;

namespace AppFinalAv4A.Core.Data;

/// <summary>
/// Clase genérica abstracta: implementa el CRUD contra un recurso REST
/// (GET / GET {id} / POST / PUT {id} / DELETE {id}).
/// Cada recurso solo define su ruta y cómo convertir modelos ↔ entidades.
///
/// Restricciones:
///   TEntity  : class, ICatalogItem → entidad de dominio que se muestra en las listas
///   TModel   : class               → JSON que devuelve la API
///   TRequest : class               → JSON que se envía en POST/PUT
/// </summary>
public abstract class CrudApiRepository<TEntity, TModel, TInput, TRequest> : ICrudRepository<TEntity, TInput>
    where TEntity : class, ICatalogItem
    where TModel : class
    where TRequest : class
{
    protected CrudApiRepository(IApiClient api) => Api = api;

    protected IApiClient Api { get; }

    /// <summary>Ruta del recurso, p. ej. "api/categorias".</summary>
    protected abstract string ResourcePath { get; }

    protected abstract TEntity ToEntity(TModel model);

    protected abstract TRequest ToRequest(TInput input);

    protected virtual string ListPath => ResourcePath;

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
    {
        var models = await Api.GetAsync<List<TModel>>(ListPath, ct).ConfigureAwait(false);
        return models.Select(ToEntity).ToList();
    }

    public async Task<TEntity> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var model = await Api.GetAsync<TModel>($"{ResourcePath}/{id}", ct).ConfigureAwait(false);
        return ToEntity(model);
    }

    public async Task<TEntity> CreateAsync(TInput input, CancellationToken ct = default)
    {
        var model = await Api.PostAsync<TRequest, TModel>(ResourcePath, ToRequest(input), ct: ct).ConfigureAwait(false);
        return ToEntity(model);
    }

    public async Task<TEntity> UpdateAsync(int id, TInput input, CancellationToken ct = default)
    {
        var model = await Api.PutAsync<TRequest, TModel>($"{ResourcePath}/{id}", ToRequest(input), ct).ConfigureAwait(false);
        return ToEntity(model);
    }

    public Task DeleteAsync(int id, CancellationToken ct = default)
        => Api.DeleteAsync($"{ResourcePath}/{id}", ct);
}
