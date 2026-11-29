using System.Text.Json.Serialization;

namespace AppFinalAv4A.Features.suppliers.Infrastructure.Models;

/// <summary>SupplierResponse del backend.</summary>
public class SupplierModel
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }
}

/// <summary>SupplierRequest del backend (POST/PUT /api/proveedores).</summary>
public class SupplierRequestModel
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }
}
