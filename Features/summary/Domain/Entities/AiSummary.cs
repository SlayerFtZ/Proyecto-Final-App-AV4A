namespace AppFinalAv4A.Features.summary.Domain.Entities;

/// <summary>Cómo se redactó el resumen: con el modelo de IA o con la plantilla local del backend.</summary>
public enum SummaryOrigin
{
    Ai,
    Local
}

/// <summary>Resumen del día recién generado (POST /api/resumen/generar).</summary>
public sealed record AiSummary(DateTime GeneratedAt, SummaryOrigin Origin, string Text)
{
    public string DateText => GeneratedAt.ToString("dd/MM/yyyy HH:mm");
}

/// <summary>Resumen guardado en el historial (GET /api/resumen/historial, últimos 10).</summary>
public sealed record SummaryHistoryItem(int Id, DateTime Date, string Text)
{
    public string DateText => Date.ToString("dd/MM/yyyy HH:mm");
}
