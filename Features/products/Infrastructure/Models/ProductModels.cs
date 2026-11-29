using System.Text.Json.Serialization;

namespace AppFinalAv4A.Features.products.Infrastructure.Models;

/// <summary>ProductResponse del backend (incluye nombres de categoría y proveedor).</summary>
public class ProductModel
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("barcode")] public string Barcode { get; set; } = string.Empty;
    [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("description")] public string? Description { get; set; }
    [JsonPropertyName("price")] public decimal Price { get; set; }
    [JsonPropertyName("stock")] public int Stock { get; set; }
    [JsonPropertyName("minimumStock")] public int MinimumStock { get; set; }
    [JsonPropertyName("type")] public string Type { get; set; } = string.Empty;
    [JsonPropertyName("expirationDate")] public DateOnly? ExpirationDate { get; set; }
    [JsonPropertyName("warrantyMonths")] public int? WarrantyMonths { get; set; }
    [JsonPropertyName("size")] public string? Size { get; set; }
    [JsonPropertyName("categoryId")] public int CategoryId { get; set; }
    [JsonPropertyName("categoryName")] public string CategoryName { get; set; } = string.Empty;
    [JsonPropertyName("supplierId")] public int SupplierId { get; set; }
    [JsonPropertyName("supplierName")] public string SupplierName { get; set; } = string.Empty;
}

/// <summary>ProductRequest del backend (POST/PUT /api/productos y cada elemento del lote).</summary>
public class ProductRequestModel
{
    [JsonPropertyName("barcode")] public string Barcode { get; set; } = string.Empty;
    [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("description")] public string? Description { get; set; }
    [JsonPropertyName("price")] public decimal Price { get; set; }
    [JsonPropertyName("stock")] public int Stock { get; set; }
    [JsonPropertyName("minimumStock")] public int MinimumStock { get; set; }
    [JsonPropertyName("type")] public string Type { get; set; } = string.Empty;

    [JsonPropertyName("expirationDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateOnly? ExpirationDate { get; set; }

    [JsonPropertyName("warrantyMonths")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? WarrantyMonths { get; set; }

    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Size { get; set; }

    [JsonPropertyName("categoryId")] public int CategoryId { get; set; }
    [JsonPropertyName("supplierId")] public int SupplierId { get; set; }
}

/// <summary>BatchRequest: POST /api/productos/lote (máx. 500).</summary>
public class BatchRequestModel
{
    [JsonPropertyName("products")] public List<ProductRequestModel> Products { get; set; } = new();
}

/// <summary>BatchResponse del backend.</summary>
public class BatchResponseModel
{
    [JsonPropertyName("received")] public int Received { get; set; }
    [JsonPropertyName("inserted")] public int Inserted { get; set; }
    [JsonPropertyName("errors")] public List<BatchErrorModel> Errors { get; set; } = new();
}

public class BatchErrorModel
{
    [JsonPropertyName("row")] public int Row { get; set; }
    [JsonPropertyName("barcode")] public string? Barcode { get; set; }
    [JsonPropertyName("message")] public string Message { get; set; } = string.Empty;
}
