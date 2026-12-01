using AppFinalAv4A.Features.scanner.Domain.Entities;

namespace AppFinalAv4A.Features.scanner.Presentation.Services;

/// <summary>
/// Toma una foto con la cámara (o la elige de la galería si el equipo no tiene cámara)
/// y la deja lista para enviar: JPEG de máximo 1280 px, bien orientada.
/// Devuelve null si el usuario cancela.
/// </summary>
public interface IPhotoService
{
    Task<PhotoFile?> TakePhotoAsync();
}
