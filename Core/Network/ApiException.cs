using System.Net;
using System.Text.Json.Serialization;

namespace AppFinalAv4A.Core.Network;

/// <summary>
/// Error devuelto por la API (o de conexión con ella).
/// </summary>
public sealed class ApiException : Exception
{
    public ApiException(HttpStatusCode? statusCode, string message, string? code = null,
                        Exception? inner = null, IReadOnlyList<string>? details = null)
        : base(message, inner)
    {
        StatusCode = statusCode;
        Code = code;
        Details = details ?? Array.Empty<string>();
    }

    /// <summary>Código HTTP; null si no hubo respuesta (sin conexión).</summary>
    public HttpStatusCode? StatusCode { get; }

    /// <summary>Campo "codigo" del ApiError del backend (p. ej. NO_ENCONTRADO).</summary>
    public string? Code { get; }

    /// <summary>Errores por campo (detalles de validación del backend).</summary>
    public IReadOnlyList<string> Details { get; }

    public bool IsUnauthorized => StatusCode == HttpStatusCode.Unauthorized;

    /// <summary>Mensaje + detalles por campo, listo para mostrar.</summary>
    public string FullMessage => Details.Count == 0
        ? Message
        : Message + "\n• " + string.Join("\n• ", Details);
}

/// <summary>
/// Formato de error del backend (GlobalExceptionHandler → ApiError).
/// </summary>
public sealed class ApiErrorResponse
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("codigo")]
    public string? Code { get; set; }

    [JsonPropertyName("mensaje")]
    public string? Message { get; set; }

    [JsonPropertyName("detalles")]
    public List<ApiErrorDetailResponse>? Details { get; set; }
}

public sealed class ApiErrorDetailResponse
{
    [JsonPropertyName("campo")]
    public string? Field { get; set; }

    [JsonPropertyName("mensaje")]
    public string? Message { get; set; }
}
