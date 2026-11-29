using System.Globalization;
using System.Text;
using AppFinalAv4A.Features.categories.Domain.Entities;
using AppFinalAv4A.Features.products.Domain.Entities;
using AppFinalAv4A.Features.suppliers.Domain.Entities;

namespace AppFinalAv4A.Features.products.Infrastructure.Import;

/// <summary>
/// Lee un CSV de productos. Encabezados (en cualquier orden, sin importar mayúsculas):
///   codigo, nombre, descripcion, precio, stock, stock_minimo, tipo,
///   caducidad, garantia_meses, talla, categoria, proveedor
/// - Separador "," o ";" (Excel en español usa ";").
/// - categoria / proveedor: nombre (como aparece en la app) o id numérico.
/// - caducidad: yyyy-MM-dd o dd/MM/yyyy.
/// Cada fila devuelve sus datos o su error; no lanza excepción por filas malas.
/// </summary>
public static class ProductCsvParser
{
    static readonly string[] Required = { "codigo", "nombre", "precio", "stock", "stock_minimo", "tipo", "categoria", "proveedor" };
    static readonly string[] DateFormats = { "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy" };

    public static async Task<IReadOnlyList<ImportRow>> ParseAsync(
        Stream stream,
        IReadOnlyList<Category> categories,
        IReadOnlyList<Supplier> suppliers,
        CancellationToken ct)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        var headerLine = await reader.ReadLineAsync(ct);
        if (string.IsNullOrWhiteSpace(headerLine))
            throw new FormatException("El archivo está vacío.");

        var delimiter = headerLine.Count(c => c == ';') > headerLine.Count(c => c == ',') ? ';' : ',';
        var headers = SplitLine(headerLine, delimiter).Select(Normalize).ToList();

        var missing = Required.Where(r => !headers.Contains(r)).ToList();
        if (missing.Count > 0)
            throw new FormatException($"Faltan columnas: {string.Join(", ", missing)}.");

        var index = headers.Select((h, i) => (h, i)).ToDictionary(x => x.h, x => x.i);
        // Si hay nombres repetidos se usa el primero.
        var categoryByName = categories.GroupBy(c => Normalize(c.Name)).ToDictionary(g => g.Key, g => g.First().Id);
        var supplierByName = suppliers.GroupBy(s => Normalize(s.Name)).ToDictionary(g => g.Key, g => g.First().Id);
        var decimalCulture = delimiter == ';' ? new CultureInfo("es-MX") : CultureInfo.InvariantCulture;

        var rows = new List<ImportRow>();
        var lineNumber = 1;   // la fila 1 es el encabezado

        while (await reader.ReadLineAsync(ct) is { } line)
        {
            ct.ThrowIfCancellationRequested();
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var cells = SplitLine(line, delimiter);
            string Get(string column) =>
                index.TryGetValue(column, out var i) && i < cells.Count ? cells[i].Trim() : string.Empty;

            var barcode = Get("codigo");
            try
            {
                var type = ProductTypeExtensions.FromApiValue(Get("tipo"));

                var input = new ProductInput(
                    Type: type,
                    Barcode: barcode,
                    Name: Get("nombre"),
                    Description: NullIfEmpty(Get("descripcion")),
                    Price: ParseDecimal(Get("precio"), decimalCulture, "precio"),
                    Stock: ParseInt(Get("stock"), "stock"),
                    MinimumStock: ParseInt(Get("stock_minimo"), "stock_minimo"),
                    CategoryId: ResolveId(Get("categoria"), categoryByName, "la categoría"),
                    SupplierId: ResolveId(Get("proveedor"), supplierByName, "el proveedor"),
                    ExpirationDate: type == ProductType.Perishable ? ParseDate(Get("caducidad")) : null,
                    WarrantyMonths: type == ProductType.Electronic ? ParseInt(Get("garantia_meses"), "garantia_meses") : null,
                    Size: type == ProductType.Clothing ? NullIfEmpty(Get("talla")) ?? throw new FormatException("Falta la talla.") : null);

                rows.Add(new ImportRow(lineNumber, barcode, input, null));
            }
            catch (Exception ex) when (ex is FormatException or ArgumentException)
            {
                rows.Add(new ImportRow(lineNumber, NullIfEmpty(barcode), null, ex.Message));
            }
        }

        return rows;
    }

    // ── Auxiliares ───────────────────────────────────────────────────────────

    /// <summary>Divide una línea CSV respetando comillas ("a, b" es una sola celda).</summary>
    static List<string> SplitLine(string line, char delimiter)
    {
        var cells = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"') { current.Append('"'); i++; }
                else inQuotes = !inQuotes;
            }
            else if (c == delimiter && !inQuotes)
            {
                cells.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        cells.Add(current.ToString());
        return cells;
    }

    static string Normalize(string text)
    {
        var decomposed = text.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var chars = decomposed.Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark);
        return new string(chars.ToArray()).Replace(' ', '_');
    }

    static string? NullIfEmpty(string value) => string.IsNullOrWhiteSpace(value) ? null : value;

    static decimal ParseDecimal(string value, IFormatProvider culture, string column)
        => decimal.TryParse(value, NumberStyles.Number, culture, out var d)
           || decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out d)
            ? d
            : throw new FormatException($"'{column}' no es un número válido: '{value}'.");

    static int ParseInt(string value, string column)
        => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)
            ? n
            : throw new FormatException($"'{column}' no es un entero válido: '{value}'.");

    static DateOnly ParseDate(string value)
        => DateOnly.TryParseExact(value, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? d
            : throw new FormatException($"'caducidad' debe ser yyyy-MM-dd o dd/MM/yyyy: '{value}'.");

    static int ResolveId(string value, Dictionary<string, int> byName, string label)
    {
        if (int.TryParse(value, out var id))
            return id;
        if (byName.TryGetValue(Normalize(value), out id))
            return id;
        throw new FormatException($"No existe {label} '{value}'. Regístrala primero en la app.");
    }
}
