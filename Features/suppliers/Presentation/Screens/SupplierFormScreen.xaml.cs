using AppFinalAv4A.Features.suppliers.Presentation.ViewModels;

namespace AppFinalAv4A.Features.suppliers.Presentation.Screens;

public partial class SupplierFormScreen : ContentPage
{
    readonly SupplierFormViewModel _viewModel;

    public SupplierFormScreen(SupplierFormViewModel viewModel)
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
