using AppFinalAv4A.Core.Network;

namespace AppFinalAv4A.Features.Shared.Presentation.Files;

/// <summary>
/// Qué hacer con un archivo descargado de la API (PDF): mostrar una vista previa,
/// guardarlo en el equipo o compartirlo con otra app.
/// </summary>
public interface IFileExportService
{
    /// <summary>Abre la pantalla de vista previa; desde ahí el usuario decide si lo descarga o lo comparte.</summary>
    Task PreviewAsync(DownloadedFile file);

    /// <summary>Abre el selector del sistema para elegir dónde guardar el archivo. Devuelve false si se canceló o falló.</summary>
    Task<bool> SaveAsync(DownloadedFile file);

    /// <summary>Abre el menú de compartir del sistema (WhatsApp, correo, etc.).</summary>
    Task ShareAsync(DownloadedFile file);
}
