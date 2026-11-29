namespace AppFinalAv4A.Features.home.Domain.Entities;

/// <summary>Resumen del día que muestra la pantalla Home.</summary>
public sealed class DaySummary
{
    public required long SalesCount { get; init; }

    public required decimal Revenue { get; init; }

    /// <summary>Alertas ya ordenadas por prioridad.</summary>
    public required IReadOnlyList<AlertItem> Alerts { get; init; }

    public required IReadOnlyList<TopSeller> TopSellers { get; init; }
}

/// <summary>Producto más vendido del día.</summary>
public sealed record TopSeller(int ProductId, string Name, long UnitsSold, int Rank);
