using System.Collections.ObjectModel;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Core.Presentation;
using AppFinalAv4A.Features.Shared.Presentation.Dialogs.Interfaces;
using AppFinalAv4A.Features.Shared.Presentation.Files;
using AppFinalAv4A.Features.Shared.Presentation.Screens;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Features.Shared.Presentation.ViewModels;

/// <summary>
/// Vista previa de un PDF descargado. Recibe el archivo por el parámetro de navegación "file".
/// El usuario decide desde aquí si lo descarga (guardar en el equipo), lo comparte o lo descarta.
/// </summary>
public partial class PdfPreviewViewModel : BaseViewModel, IQueryAttributable
{
    // Ancho de render: nítido en pantallas de teléfono sin gastar demasiada memoria.
    const int RenderWidth = 1080;

    // Un PDF de 5000 filas puede tener cientos de páginas: la vista previa muestra las primeras.
    const int MaxPreviewPages = 20;

    readonly IFileExportService _files;
    readonly IPdfPageRenderer _renderer;
    readonly IAppDialogService _dialogs;

    DownloadedFile? _file;
    bool _started;

    public PdfPreviewViewModel(
        IFileExportService files,
        IPdfPageRenderer renderer,
        IAppDialogService dialogs,
        ILocalizationService loc) : base(loc)
    {
        _files = files;
        _renderer = renderer;
        _dialogs = dialogs;
    }

    public ObservableCollection<ImageSource> Pages { get; } = new();

    [ObservableProperty] private string title = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNote))]
    private string note = string.Empty;

    public bool HasNote => Note.Length > 0;

    protected override string DefaultErrorMessage => T("Couldn't show the preview.");

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(PdfPreviewScreen.FileParameter, out var value) && value is DownloadedFile file)
        {
            _file = file;
            Title = file.FileName;
        }
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        // OnAppearing se repite al volver desde el selector del sistema: solo se renderiza una vez.
        if (_file is null || _started)
            return;
        _started = true;

        if (!_renderer.IsSupported)
        {
            ErrorMessage = T("Preview isn't available on this device. You can still download or share the file.");
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var total = await _renderer.RenderAsync(_file.Content, RenderWidth, MaxPreviewPages, bytes =>
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    // La primera página ya se ve mientras se generan las demás.
                    IsBusy = false;
                    Pages.Add(ImageSource.FromStream(() => new MemoryStream(bytes)));
                }));

            if (total > MaxPreviewPages)
            {
                Note = string.Format(T("Showing the first {0} of {1} pages. Download the file to see all of them."),
                    MaxPreviewPages, total);
            }
        }
        catch (Exception)
        {
            ErrorMessage = T("Couldn't show the preview. You can still download or share the file.");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DownloadAsync()
    {
        if (_file is null || IsExporting)
            return;

        try
        {
            IsExporting = true;
            ErrorMessage = null;

            if (await _files.SaveAsync(_file))
                await _dialogs.ShowSuccessAsync(T("The PDF was saved on your device."), T("Saved"));
        }
        catch (Exception)
        {
            ErrorMessage = T("Couldn't save the file.");
        }
        finally
        {
            IsExporting = false;
        }
    }

    [RelayCommand]
    private async Task ShareAsync()
    {
        if (_file is null || IsExporting)
            return;

        try
        {
            IsExporting = true;
            ErrorMessage = null;
            await _files.ShareAsync(_file);
        }
        catch (Exception)
        {
            ErrorMessage = T("Couldn't share the file.");
        }
        finally
        {
            IsExporting = false;
        }
    }

    [RelayCommand]
    private Task CloseAsync() => Shell.Current.GoToAsync("..");
}
