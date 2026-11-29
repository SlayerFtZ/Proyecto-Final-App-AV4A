using AppFinalAv4A.Features.reports.Presentation.ViewModels;

namespace AppFinalAv4A.Features.reports.Presentation.Screens;

public partial class ReportsScreen : ContentPage
{
    readonly ReportsViewModel _viewModel;

    public ReportsScreen(ReportsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCurrentCommand.ExecuteAsync(null);
    }
}
