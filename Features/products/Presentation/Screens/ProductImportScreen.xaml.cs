using AppFinalAv4A.Features.products.Presentation.ViewModels;

namespace AppFinalAv4A.Features.products.Presentation.Screens;

public partial class ProductImportScreen : ContentPage
{
    public ProductImportScreen(ProductImportViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
