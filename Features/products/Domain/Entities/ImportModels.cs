namespace AppFinalAv4A.Features.products.Domain.Entities;

/// <summary>Avance de la importación (se reporta con IProgress&lt;ImportProgress&gt;).</summary>
public sealed record ImportProgress(int Processed, int Total, int Inserted, int Failed)
{
    public double Fraction => Total == 0 ? 0 : (double)Processed / Total;
}

/// <summary>Error de una fila del archivo.</summary>
public sealed record ImportRowError(int Row, string? Barcode, string Message);

/// <summary>Resultado final de la importación.</summary>
public sealed record ImportResult(int Total, int Processed, int Inserted, IReadOnlyList<ImportRowError> Errors, bool WasCancelled);

/// <summary>Fila del CSV ya interpretada: o trae datos válidos, o trae el error.</summary>
public sealed record ImportRow(int Row, string? Barcode, ProductInput? Input, string? Error);
