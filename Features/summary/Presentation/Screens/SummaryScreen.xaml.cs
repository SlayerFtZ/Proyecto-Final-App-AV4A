using AppFinalAv4A.Features.summary.Presentation.ViewModels;

namespace AppFinalAv4A.Features.summary.Presentation.Screens;

public partial class SummaryScreen : ContentPage
{
    readonly SummaryViewModel _viewModel;

    public SummaryScreen(SummaryViewModel viewModel)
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
