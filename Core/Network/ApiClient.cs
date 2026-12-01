using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace AppFinalAv4A.Core.Network;

/// <summary>
/// Implementación de IApiClient: agrega el JWT (Authorization: Bearer) y
/// convierte las respuestas de error del backend en ApiException.
/// </summary>
public sealed class ApiClient : IApiClient
{
    static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    static readonly Uri BaseUri = new(ApiConfig.BaseUrl);

    readonly HttpClient _http;
    readonly IAccessTokenProvider _tokens;

    public ApiClient(HttpClient http, IAccessTokenProvider tokens)
    {
        _http = http;
        _tokens = tokens;
    }

    public Task<TResponse> GetAsync<TResponse>(string path, CancellationToken ct = default)
        where TResponse : class
        => SendAsync<TResponse>(HttpMethod.Get, path, content: null, authorize: true, ct);

    public Task<TResponse> PostAsync<TRequest, TResponse>(
        string path, TRequest body, bool authorize = true, CancellationToken ct = default)
        where TResponse : class
        => SendAsync<TResponse>(HttpMethod.Post, path, JsonContent.Create(body, options: JsonOptions), authorize, ct);

    public Task<TResponse> PutAsync<TRequest, TResponse>(
        string path, TRequest body, CancellationToken ct = default)
        where TResponse : class
        => SendAsync<TResponse>(HttpMethod.Put, path, JsonContent.Create(body, options: JsonOptions), authorize: true, ct);

    public Task<TResponse> PostFileAsync<TResponse>(
        string path, string fieldName, string fileName, string contentType, byte[] content,
        TimeSpan? timeout = null, CancellationToken ct = default)
        where TResponse : class
    {
        var file = new ByteArrayContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        var form = new MultipartFormDataContent { { file, fieldName, fileName } };
        return SendAsync<TResponse>(HttpMethod.Post, path, form, authorize: true, ct, timeout);
    }

    public async Task<DownloadedFile> GetFileAsync(string path, TimeSpan? timeout = null, CancellationToken ct = default)
    {
        using var response = await SendRawAsync(HttpMethod.Get, path, content: null, authorize: true, ct, timeout)
            .ConfigureAwait(false);

        var bytes = await response.Content.ReadAsByteArrayAsync(ct).ConfigureAwait(false);
        var disposition = response.Content.Headers.ContentDisposition;
        var name = disposition?.FileNameStar ?? disposition?.FileName;
        return new DownloadedFile(
            SafeFileName(name, path),
            response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream",
            bytes);
    }

    /// <summary>Nombre apto para guardar en disco: sin comillas, rutas ni caracteres inválidos.</summary>
    static string SafeFileName(string? headerName, string path)
    {
        var name = Path.GetFileName((headerName ?? string.Empty).Trim('"'));
        if (string.IsNullOrWhiteSpace(name))
            name = Path.GetFileName(path.Split('?')[0]) + ".pdf";
        foreach (var invalid in Path.GetInvalidFileNameChars())
            name = name.Replace(invalid, '_');
        return name;
    }

    public async Task DeleteAsync(string path, CancellationToken ct = default)
    {
        using var response = await SendRawAsync(HttpMethod.Delete, path, content: null, authorize: true, ct)
            .ConfigureAwait(false);
    }

    // ── Privados ──────────────────────────────────────────────────────────────

    async Task<TResponse> SendAsync<TResponse>(
        HttpMethod method, string path, HttpContent? content, bool authorize, CancellationToken ct,
        TimeSpan? timeout = null)
        where TResponse : class
    {
        using var response = await SendRawAsync(method, path, content, authorize, ct, timeout).ConfigureAwait(false);

        return await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, ct).ConfigureAwait(false)
               ?? throw new ApiException(response.StatusCode, "La respuesta del servidor llegó vacía.");
    }

    async Task<HttpResponseMessage> SendRawAsync(
        HttpMethod method, string path, HttpContent? content, bool authorize, CancellationToken ct,
        TimeSpan? timeout = null)
    {
        using var request = new HttpRequestMessage(method, new Uri(BaseUri, path)) { Content = content };

        if (authorize)
        {
            var token = await _tokens.GetAccessTokenAsync().ConfigureAwait(false);
            if (string.IsNullOrEmpty(token))
                throw new ApiException(HttpStatusCode.Unauthorized, "Tu sesión expiró. Inicia sesión de nuevo.");

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        // Tiempo límite propio, sin perder la cancelación que venga del llamador.
        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutSource.CancelAfter(timeout ?? ApiConfig.RequestTimeout);

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request, timeoutSource.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new ApiException(HttpStatusCode.RequestTimeout,
                "El servidor tardó demasiado en responder. Inténtalo de nuevo.");
        }
        catch (HttpRequestException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[API] {method} {request.RequestUri} → {ex.GetType().Name}: {ex.Message} | {ex.InnerException?.Message}");
            throw new ApiException(null,
                "No se pudo conectar con el servidor. Revisa tu conexión.", inner: ex);
        }

        if (response.IsSuccessStatusCode)
            return response;

        var status = response.StatusCode;
        var error = await TryReadErrorAsync(response, ct).ConfigureAwait(false);
        response.Dispose();

        var details = error?.Details?
            .Where(d => !string.IsNullOrWhiteSpace(d.Message))
            .Select(d => d.Message!)
            .ToList();

        throw new ApiException(status,
            error?.Message ?? $"El servidor respondió con un error ({(int)status}).",
            error?.Code,
            details: details);
    }

    static async Task<ApiErrorResponse?> TryReadErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<ApiErrorResponse>(JsonOptions, ct).ConfigureAwait(false);
        }
        catch
        {
            return null; // El cuerpo no era JSON con el formato ApiError.
        }
    }
}
