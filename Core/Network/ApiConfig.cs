namespace AppFinalAv4A.Core.Network;

/// <summary>
/// Configuración de la API REST (backend Spring Boot).
/// </summary>
public static class ApiConfig
{
    // IP de tu PC en la red WiFi (PowerShell: ipconfig → "Dirección IPv4").
    // El celular y la PC deben estar conectados a la MISMA red.
    // Debe terminar en "/".
    public const string BaseUrl = "http://172.16.31.254:8080/";

    // Tiempo máximo de espera por petición.
    public static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(20);
}
