namespace AppFinalAv4A.Features.Shared.Presentation.Scanner;

/// <summary>
/// Abre la cámara a pantalla completa y devuelve el código de barras leído.
/// Devuelve null si el usuario cierra la cámara, no da permiso o el equipo no tiene cámara.
/// </summary>
public interface IBarcodeScannerService
{
    Task<string?> ScanAsync();
}
