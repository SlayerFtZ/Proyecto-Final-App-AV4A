using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.Shared.Presentation.Files;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppFinalAv4A.Core.Presentation;

/// <summary>
/// Clase base abstracta de los ViewModels que consumen la API:
/// estado de carga, mensaje de error y traducción de excepciones a texto.
/// </summary>
public abstract partial class BaseViewModel : ObservableObject
{
    protected BaseViewModel(ILocalizationService localization)
    {
        Localization = localization;
    }

    protected ILocalizationService Localization { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    private bool isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? errorMessage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotExporting))]
    private bool isExporting;

    public bool IsNotBusy => !IsBusy;
    public bool IsNotExporting => !IsExporting;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    /// <summary>Mensaje genérico de la pantalla cuando el error no es de la API.</summary>
    protected abstract string DefaultErrorMessage { get; }

    /// <summary>Convierte una excepción en un mensaje para el usuario.</summary>
    protected virtual string ResolveErrorMessage(Exception ex) => ex switch
    {
        ApiException api => api.FullMessage,
        _ => DefaultErrorMessage
    };

    protected string T(string text) => Localization.GetString(text);

    /// <summary>
    /// Descarga un archivo de la API y abre su vista previa (desde ahí se descarga o se comparte).
    /// Los errores quedan en <see cref="ErrorMessage"/>; si la sesión expiró vuelve al login.
    /// </summary>
    protected async Task RunExportAsync(IFileExportService files, Func<Task<DownloadedFile>> download)
    {
        if (IsExporting)
            return;

        try
        {
            IsExporting = true;
            ErrorMessage = null;
            await files.PreviewAsync(await download());
        }
        catch (ApiException ex) when (ex.IsUnauthorized)
        {
            await Shell.Current.GoToAsync("//LoginScreen");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex is ApiException ? ResolveErrorMessage(ex) : T("Couldn't export the PDF.");
        }
        finally
        {
            IsExporting = false;
        }
    }
}
