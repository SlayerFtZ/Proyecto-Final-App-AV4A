namespace AppFinalAv4A.Core.Network;

/// <summary>Archivo descargado de la API (p. ej. un PDF). El nombre viene del Content-Disposition.</summary>
public sealed record DownloadedFile(string FileName, string ContentType, byte[] Content);
