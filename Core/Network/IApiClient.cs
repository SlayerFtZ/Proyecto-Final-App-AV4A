namespace AppFinalAv4A.Core.Network;

/// <summary>
/// Cliente HTTP de la API. Los métodos genéricos deserializan la respuesta
/// al tipo pedido (restricción: T debe ser una clase).
/// </summary>
public interface IApiClient
{
    Task<TResponse> GetAsync<TResponse>(string path, CancellationToken ct = default)
        where TResponse : class;

    Task<TResponse> PostAsync<TRequest, TResponse>(
        string path, TRequest body, bool authorize = true, CancellationToken ct = default)
        where TResponse : class;

    Task<TResponse> PutAsync<TRequest, TResponse>(
        string path, TRequest body, CancellationToken ct = default)
        where TResponse : class;

    Task DeleteAsync(string path, CancellationToken ct = default);

    /// <summary>Descarga un archivo (GET) con su nombre sugerido por el servidor.</summary>
    Task<DownloadedFile> GetFileAsync(string path, TimeSpan? timeout = null, CancellationToken ct = default);

    /// <summary>
    /// Envía un archivo como multipart/form-data (campo <paramref name="fieldName"/>).
    /// <paramref name="timeout"/> reemplaza el tiempo límite por defecto (útil para llamadas de IA).
    /// </summary>
    Task<TResponse> PostFileAsync<TResponse>(
        string path, string fieldName, string fileName, string contentType, byte[] content,
        TimeSpan? timeout = null, CancellationToken ct = default)
        where TResponse : class;
}
