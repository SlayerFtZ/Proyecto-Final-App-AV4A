using System.Text.Json.Serialization;

namespace AppFinalAv4A.Features.summary.Infrastructure.Models;

/// <summary>SummaryResponse del backend (POST /api/resumen/generar). Solo los campos que usa la pantalla.</summary>
public class GeneratedSummaryModel
{
    [JsonPropertyName("generatedAt")] public string GeneratedAt { get; set; } = string.Empty;

    /// <summary>"IA" o "LOCAL".</summary>
    [JsonPropertyName("origin")] public string? Origin { get; set; }

    [JsonPropertyName("text")] public string? Text { get; set; }
}

/// <summary>SummaryHistoryItem del backend (GET /api/resumen/historial).</summary>
public class SummaryHistoryModel
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("fecha")] public string Fecha { get; set; } = string.Empty;
    [JsonPropertyName("text")] public string Text { get; set; } = string.Empty;
}

/// <summary>Cuerpo vacío para el POST (el endpoint no recibe datos).</summary>
public sealed class EmptyRequest
{
}
