namespace AppFinalAv4A.Core.Network;

/// <summary>
/// Entrega el JWT de la API del usuario autenticado (o null si no hay sesión válida).
/// Lo implementa la feature de autenticación.
/// </summary>
public interface IAccessTokenProvider
{
    Task<string?> GetAccessTokenAsync();
}
