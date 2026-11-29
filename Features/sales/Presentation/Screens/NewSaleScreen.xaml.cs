using AppFinalAv4A.Features.sales.Presentation.ViewModels;

namespace AppFinalAv4A.Features.sales.Presentation.Screens;

public partial class NewSaleScreen : ContentPage
{
    readonly NewSaleViewModel _viewModel;

    public NewSaleScreen(NewSaleViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Carga el catálogo para buscar y escanear.
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}
