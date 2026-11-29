using AppFinalAv4A.Features.products.Presentation.ViewModels;

namespace AppFinalAv4A.Features.products.Presentation.Screens;

public partial class ProductFormScreen : ContentPage
{
    readonly ProductFormViewModel _viewModel;

    public ProductFormScreen(ProductFormViewModel viewModel)
    {
        InitializeComponent();
        // El ViewModel recibe el parámetro "id" (IQueryAttributable) antes de OnAppearing.
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}
