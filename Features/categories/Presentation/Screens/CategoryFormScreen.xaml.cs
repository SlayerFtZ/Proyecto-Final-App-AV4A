using AppFinalAv4A.Features.categories.Presentation.ViewModels;

namespace AppFinalAv4A.Features.categories.Presentation.Screens;

public partial class CategoryFormScreen : ContentPage
{
    readonly CategoryFormViewModel _viewModel;

    public CategoryFormScreen(CategoryFormViewModel viewModel)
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
