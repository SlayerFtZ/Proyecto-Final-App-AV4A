namespace AppFinalAv4A.Features.products.Domain.Entities;

/// <summary>Datos que captura el formulario de producto (o una fila del CSV).</summary>
public sealed record ProductInput(
    ProductType Type,
    string Barcode,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    int MinimumStock,
    int CategoryId,
    int SupplierId,
    DateOnly? ExpirationDate,
    int? WarrantyMonths,
    string? Size);
