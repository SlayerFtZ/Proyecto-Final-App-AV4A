using System.Text.Json.Serialization;

namespace AppFinalAv4A.Features.reports.Infrastructure.Models;

/// <summary>TotalByCategoryRow (GET /api/reportes/total-por-categoria).</summary>
public class TotalByCategoryModel
{
    [JsonPropertyName("idCategoria")] public int IdCategoria { get; set; }
    [JsonPropertyName("categoria")] public string Categoria { get; set; } = string.Empty;
    [JsonPropertyName("unidadesVendidas")] public long UnidadesVendidas { get; set; }
    [JsonPropertyName("totalVendido")] public decimal TotalVendido { get; set; }
}

/// <summary>LowStockBySupplierRow (GET /api/reportes/stock-bajo-por-proveedor).</summary>
public class LowStockBySupplierModel
{
    [JsonPropertyName("idProveedor")] public int IdProveedor { get; set; }
    [JsonPropertyName("proveedorNombre")] public string ProveedorNombre { get; set; } = string.Empty;
    [JsonPropertyName("telefono")] public string? Telefono { get; set; }
    [JsonPropertyName("correo")] public string? Correo { get; set; }
    [JsonPropertyName("idProducto")] public int IdProducto { get; set; }
    [JsonPropertyName("codigoBarras")] public string CodigoBarras { get; set; } = string.Empty;
    [JsonPropertyName("productoNombre")] public string ProductoNombre { get; set; } = string.Empty;
    [JsonPropertyName("stock")] public int Stock { get; set; }
    [JsonPropertyName("stockMinimo")] public int StockMinimo { get; set; }
    [JsonPropertyName("tipo")] public string Tipo { get; set; } = string.Empty;
}

/// <summary>SaleDetailRow (GET /api/reportes/ventas-detalle).</summary>
public class SaleDetailModel
{
    [JsonPropertyName("idVenta")] public int IdVenta { get; set; }
    [JsonPropertyName("fecha")] public string Fecha { get; set; } = string.Empty;
    [JsonPropertyName("total")] public decimal Total { get; set; }
    [JsonPropertyName("idDetalle")] public int IdDetalle { get; set; }
    [JsonPropertyName("cantidad")] public int Cantidad { get; set; }
    [JsonPropertyName("precioUnitario")] public decimal PrecioUnitario { get; set; }
    [JsonPropertyName("idProducto")] public int IdProducto { get; set; }
    [JsonPropertyName("productoNombre")] public string ProductoNombre { get; set; } = string.Empty;
    [JsonPropertyName("codigoBarras")] public string CodigoBarras { get; set; } = string.Empty;
}

/// <summary>ProductDetailRow (GET /api/reportes/productos-detalle).</summary>
public class ProductDetailModel
{
    [JsonPropertyName("idProducto")] public int IdProducto { get; set; }
    [JsonPropertyName("codigoBarras")] public string CodigoBarras { get; set; } = string.Empty;
    [JsonPropertyName("nombre")] public string Nombre { get; set; } = string.Empty;
    [JsonPropertyName("precio")] public decimal Precio { get; set; }
    [JsonPropertyName("stock")] public int Stock { get; set; }
    [JsonPropertyName("stockMinimo")] public int StockMinimo { get; set; }
    [JsonPropertyName("tipo")] public string Tipo { get; set; } = string.Empty;
    [JsonPropertyName("categoriaNombre")] public string CategoriaNombre { get; set; } = string.Empty;
    [JsonPropertyName("proveedorNombre")] public string ProveedorNombre { get; set; } = string.Empty;
}
