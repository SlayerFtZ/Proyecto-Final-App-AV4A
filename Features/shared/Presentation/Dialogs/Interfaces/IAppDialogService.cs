
namespace AppFinalAv4A.Features.Shared.Presentation.Dialogs.Interfaces;

public interface IAppDialogService
{
    Task ShowSuccessAsync(
        string message,
        string title = "¡Operación exitosa!");

    Task ShowErrorAsync(
        string message,
        string title = "Ocurrió un error");

    Task<bool> ConfirmLogoutAsync();

    /// <summary>Confirma la eliminación de un registro (producto, categoría, proveedor).</summary>
    Task<bool> ConfirmDeleteAsync(string itemName);

    Task ShowLanguageUpdatedAsync(string languageName);
}
