using AppFinalAv4A.Features.Shared.Presentation.ViewModels;

namespace AppFinalAv4A.Features.Shared.Presentation.Screens;

public partial class PdfPreviewScreen : ContentPage
{
    /// <summary>Clave del parámetro de navegación con el DownloadedFile.</summary>
    public const string FileParameter = "file";

    readonly PdfPreviewViewModel _viewModel;

    public PdfPreviewScreen(PdfPreviewViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}
