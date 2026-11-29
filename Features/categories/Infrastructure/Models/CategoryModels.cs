using System.Text.Json.Serialization;

namespace AppFinalAv4A.Features.categories.Infrastructure.Models;

/// <summary>CategoryResponse del backend.</summary>
public class CategoryModel
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

/// <summary>CategoryRequest del backend (POST/PUT /api/categorias).</summary>
public class CategoryRequestModel
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
