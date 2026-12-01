using System.Text.Json.Serialization;

namespace AppFinalAv4A.Features.scanner.Infrastructure.Models;

/// <summary>ProductSuggestionResponse del backend (POST /api/scanner/analizar-foto).</summary>
public class ProductSuggestionModel
{
    [JsonPropertyName("suggestedName")] public string? SuggestedName { get; set; }
    [JsonPropertyName("suggestedCategory")] public string? SuggestedCategory { get; set; }

    /// <summary>null si ninguna categoría del usuario coincide.</summary>
    [JsonPropertyName("suggestedCategoryId")] public int? SuggestedCategoryId { get; set; }

    /// <summary>"Perecedero" | "Electronico" | "Ropa" | null.</summary>
    [JsonPropertyName("productType")] public string? ProductType { get; set; }

    [JsonPropertyName("description")] public string? Description { get; set; }
}
