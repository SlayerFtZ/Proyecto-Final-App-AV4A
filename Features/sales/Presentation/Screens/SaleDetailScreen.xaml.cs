using AppFinalAv4A.Features.sales.Presentation.ViewModels;

namespace AppFinalAv4A.Features.sales.Presentation.Screens;

public partial class SaleDetailScreen : ContentPage
{
    readonly SaleDetailViewModel _viewModel;

    public SaleDetailScreen(SaleDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // "id" llega antes por IQueryAttributable.
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}
