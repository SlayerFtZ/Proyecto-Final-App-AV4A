using AppFinalAv4A.Features.sales.Presentation.ViewModels;

namespace AppFinalAv4A.Features.sales.Presentation.Screens;

public partial class SalesScreen : ContentPage
{
    readonly SalesViewModel _viewModel;

    public SalesScreen(SalesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Se recarga al volver de "Nueva venta" o del detalle.
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}
