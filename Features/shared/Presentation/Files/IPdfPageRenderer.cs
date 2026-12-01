namespace AppFinalAv4A.Features.Shared.Presentation.Files;

/// <summary>Convierte las páginas de un PDF en imágenes JPEG para la vista previa.</summary>
public interface IPdfPageRenderer
{
    /// <summary>false en plataformas sin renderizador de PDF (iOS / Mac Catalyst por ahora).</summary>
    bool IsSupported { get; }

    /// <summary>
    /// Renderiza hasta <paramref name="maxPages"/> páginas, una a una, avisando con
    /// <paramref name="onPage"/> (desde un hilo de fondo). Devuelve el total de páginas del PDF.
    /// </summary>
    Task<int> RenderAsync(byte[] pdf, int width, int maxPages, Action<byte[]> onPage, CancellationToken ct = default);
}
