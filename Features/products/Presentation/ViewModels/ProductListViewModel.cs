using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Presentation;
using AppFinalAv4A.Features.products.Domain.Entities;
using AppFinalAv4A.Features.products.Domain.Repositories;
using AppFinalAv4A.Features.products.Presentation.Screens;
using AppFinalAv4A.Features.Shared.Presentation.Dialogs.Interfaces;
using AppFinalAv4A.Features.Shared.Presentation.Scanner;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Features.products.Presentation.ViewModels;

/// <summary>
/// Lista de productos: hereda la lista genérica y agrega el filtro por tipo.
/// Items es una ObservableCollection&lt;Product&gt; con Perecederos, Electrónicos y Ropa mezclados;
/// cada uno muestra su ícono y su dato propio (polimorfismo).
/// </summary>
public sealed class ProductListViewModel : CatalogListViewModel<Product, ProductInput>
{
    readonly IBarcodeScannerService _scanner;
    ProductType? _typeFilter;

    public ProductListViewModel(
        IProductRepository repository,
        IAppDialogService dialogs,
        IBarcodeScannerService scanner,
        ILocalizationService loc)
        : base(repository, dialogs, loc)
    {
        _scanner = scanner;
        FilterCommand = new RelayCommand<string>(SetFilter);
        ImportCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync(nameof(ProductImportScreen)));
        ScanCommand = new AsyncRelayCommand(ScanAsync);
        CreateFromSearchCommand = new AsyncRelayCommand(
            () => Shell.Current.GoToAsync($"{nameof(ProductFormScreen)}?barcode={Uri.EscapeDataString(SearchText.Trim())}"));
    }

    public IRelayCommand<string> FilterCommand { get; }
    public IAsyncRelayCommand ImportCommand { get; }

    /// <summary>Abre la cámara y busca por el código leído.</summary>
    public IAsyncRelayCommand ScanCommand { get; }

    /// <summary>"Crear producto con este código" cuando la búsqueda por código no encuentra nada.</summary>
    public IAsyncRelayCommand CreateFromSearchCommand { get; }

    /// <summary>La búsqueda es un código de barras (8–14 dígitos) y no hay resultados.</summary>
    public bool CanCreateFromSearch
    {
        get
        {
            var text = SearchText.Trim();
            return IsEmpty && text.Length is >= 8 and <= 14 && text.All(char.IsDigit);
        }
    }

    public string CreateFromSearchText => string.Format(T("Create product {0}"), SearchText.Trim());

    protected override void OnFiltered()
    {
        OnPropertyChanged(nameof(CanCreateFromSearch));
        OnPropertyChanged(nameof(CreateFromSearchText));
    }

    async Task ScanAsync()
    {
        var code = await _scanner.ScanAsync();
        if (string.IsNullOrEmpty(code))
            return;

        // Se quita el filtro de tipo para que el producto aparezca sea del tipo que sea.
        if (_typeFilter is not null)
            SetFilter(null);

        SearchText = code;
    }

    public bool IsAllFilter => _typeFilter is null;
    public bool IsPerishableFilter => _typeFilter == ProductType.Perishable;
    public bool IsElectronicFilter => _typeFilter == ProductType.Electronic;
    public bool IsClothingFilter => _typeFilter == ProductType.Clothing;

    protected override string FormRoute => nameof(ProductFormScreen);
    public override string EmptyText => T("No products found.");
    protected override string DefaultErrorMessage => T("Couldn't load products.");

    protected override bool Include(Product item) => _typeFilter is null || item.Type == _typeFilter;

    void SetFilter(string? filter)
    {
        _typeFilter = Enum.TryParse<ProductType>(filter, out var type) ? type : null;

        OnPropertyChanged(nameof(IsAllFilter));
        OnPropertyChanged(nameof(IsPerishableFilter));
        OnPropertyChanged(nameof(IsElectronicFilter));
        OnPropertyChanged(nameof(IsClothingFilter));
        ApplyFilter();
    }
}
