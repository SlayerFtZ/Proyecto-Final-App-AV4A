using AppFinalAv4A.Features.categories.Domain.Entities;
using AppFinalAv4A.Features.products.Domain.Entities;
using AppFinalAv4A.Features.products.Presentation.ViewModels;
using AppFinalAv4A.Features.suppliers.Domain.Entities;

namespace AppFinalAv4A.Features.products.Presentation.Screens;

public partial class ProductsScreen : ContentPage
{
    readonly CatalogViewModel _viewModel;

    public ProductsScreen(CatalogViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Al entrar a la pestaña o al volver de un formulario se recarga la sección activa.
        await _viewModel.ReloadCurrentAsync();
    }

    /// <summary>
    /// "Deslizar para eliminar": el SwipeItem trae el elemento en su BindingContext
    /// y se delega al comando Delete de la lista correspondiente (que confirma antes).
    /// </summary>
    async void OnDeleteInvoked(object? sender, EventArgs e)
    {
        if (sender is not SwipeItem { BindingContext: { } item })
            return;

        switch (item)
        {
            case Product product:
                await _viewModel.Products.DeleteCommand.ExecuteAsync(product);
                break;
            case Category category:
                await _viewModel.Categories.DeleteCommand.ExecuteAsync(category);
                break;
            case Supplier supplier:
                await _viewModel.Suppliers.DeleteCommand.ExecuteAsync(supplier);
                break;
        }
    }
}
