using AppFinalAv4A.Features.categories.Presentation.ViewModels;
using AppFinalAv4A.Features.suppliers.Presentation.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Features.products.Presentation.ViewModels;

public enum CatalogSection
{
    Products,
    Categories,
    Suppliers
}

/// <summary>
/// Pestaña "Productos": selector Productos · Categorías · Proveedores.
/// Contiene una lista por sección; el botón + crea en la sección activa.
/// </summary>
public partial class CatalogViewModel : ObservableObject
{
    public CatalogViewModel(
        ProductListViewModel products,
        CategoryListViewModel categories,
        SupplierListViewModel suppliers)
    {
        Products = products;
        Categories = categories;
        Suppliers = suppliers;
    }

    public ProductListViewModel Products { get; }
    public CategoryListViewModel Categories { get; }
    public SupplierListViewModel Suppliers { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsProductsSection), nameof(IsCategoriesSection), nameof(IsSuppliersSection))]
    private CatalogSection section = CatalogSection.Products;

    public bool IsProductsSection => Section == CatalogSection.Products;
    public bool IsCategoriesSection => Section == CatalogSection.Categories;
    public bool IsSuppliersSection => Section == CatalogSection.Suppliers;

    [RelayCommand]
    private Task SelectSectionAsync(string name)
    {
        if (Enum.TryParse<CatalogSection>(name, out var target))
            Section = target;
        return ReloadCurrentAsync();
    }

    [RelayCommand]
    private Task NewAsync() => Section switch
    {
        CatalogSection.Categories => Categories.NewCommand.ExecuteAsync(null),
        CatalogSection.Suppliers => Suppliers.NewCommand.ExecuteAsync(null),
        _ => Products.NewCommand.ExecuteAsync(null)
    };

    /// <summary>Se llama al entrar a la pestaña o al volver de un formulario.</summary>
    public Task ReloadCurrentAsync() => Section switch
    {
        CatalogSection.Categories => Categories.LoadCommand.ExecuteAsync(null),
        CatalogSection.Suppliers => Suppliers.LoadCommand.ExecuteAsync(null),
        _ => Products.LoadCommand.ExecuteAsync(null)
    };
}
