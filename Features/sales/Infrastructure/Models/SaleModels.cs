using System.Text.Json.Serialization;

namespace AppFinalAv4A.Features.sales.Infrastructure.Models;

/// <summary>SaleResponse del backend.</summary>
public class SaleModel
{
    [JsonPropertyName("id")] public int Id { get; set; }

    // LocalDateTime de Java: se lee como texto porque puede traer más de 7 decimales.
    [JsonPropertyName("fecha")] public string Fecha { get; set; } = string.Empty;

    [JsonPropertyName("total")] public decimal Total { get; set; }
    [JsonPropertyName("items")] public List<SaleItemModel> Items { get; set; } = new();
}

public class SaleItemModel
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("productId")] public int ProductId { get; set; }
    [JsonPropertyName("productName")] public string ProductName { get; set; } = string.Empty;
    [JsonPropertyName("quantity")] public int Quantity { get; set; }
    [JsonPropertyName("unitPrice")] public decimal UnitPrice { get; set; }
    [JsonPropertyName("subtotal")] public decimal Subtotal { get; set; }
}

/// <summary>SaleRequest: POST /api/ventas.</summary>
public class SaleRequestModel
{
    [JsonPropertyName("items")] public List<SaleItemRequestModel> Items { get; set; } = new();
}

public class SaleItemRequestModel
{
    [JsonPropertyName("productId")] public int ProductId { get; set; }
    [JsonPropertyName("quantity")] public int Quantity { get; set; }
    // Sin unitPrice: el backend usa el precio actual del producto.
}
