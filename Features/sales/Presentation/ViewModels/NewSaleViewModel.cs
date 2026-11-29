using System.Collections.ObjectModel;
using System.Globalization;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Core.Presentation;
using AppFinalAv4A.Features.products.Domain.Entities;
using AppFinalAv4A.Features.products.Domain.Repositories;
using AppFinalAv4A.Features.sales.Domain.Entities;
using AppFinalAv4A.Features.sales.Domain.Repositories;
using AppFinalAv4A.Features.Shared.Presentation.Dialogs.Interfaces;
using AppFinalAv4A.Features.Shared.Presentation.Scanner;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Features.sales.Presentation.ViewModels;

/// <summary>
/// Nueva venta: se agregan productos escaneando el código o buscándolos a mano,
/// se ajustan cantidades y se cobra (POST /api/ventas descuenta el stock).
/// </summary>
public partial class NewSaleViewModel : BaseViewModel
{
    const int MaxSuggestions = 8;
    static readonly CultureInfo MoneyCulture = new("es-MX");

    readonly IProductRepository _products;
    readonly ISaleRepository _sales;
    readonly IBarcodeScannerService _scanner;
    readonly IAppDialogService _dialogs;

    List<Product> _catalog = new();
    bool _loaded;

    public NewSaleViewModel(
        IProductRepository products,
        ISaleRepository sales,
        IBarcodeScannerService scanner,
        IAppDialogService dialogs,
        ILocalizationService loc)
        : base(loc)
    {
        _products = products;
        _sales = sales;
        _scanner = scanner;
        _dialogs = dialogs;
    }

    public ObservableCollection<CartLine> Cart { get; } = new();
    public ObservableCollection<Product> Suggestions { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSearching), nameof(ShowCart), nameof(IsCartEmpty))]
    private string searchText = string.Empty;

    [ObservableProperty] private string totalText = "$0.00";
    [ObservableProperty] private int unitsCount;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotCheckingOut))]
    [NotifyCanExecuteChangedFor(nameof(CheckoutCommand))]
    private bool isCheckingOut;

    public bool IsSearching => !string.IsNullOrWhiteSpace(SearchText);
    public bool ShowCart => !IsSearching;
    public bool HasItems => Cart.Count > 0;
    public bool IsCartEmpty => !HasItems && !IsSearching;
    public bool HasNoSuggestions => IsSearching && Suggestions.Count == 0;
    public bool IsNotCheckingOut => !IsCheckingOut;

    /// <summary>Tocar una sugerencia la agrega al carrito.</summary>
    public Product? SelectedSuggestion
    {
        get => null;
        set
        {
            if (value is null)
                return;
            AddProduct(value);
            OnPropertyChanged();   // la lista vuelve a "sin selección"
        }
    }

    protected override string DefaultErrorMessage => T("Couldn't register the sale.");

    // ── Carga del catálogo (para buscar y escanear) ──────────────────────────

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (_loaded)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;
            _catalog = (await _products.GetAllAsync()).ToList();
            _loaded = true;
        }
        catch (ApiException ex) when (ex.IsUnauthorized)
        {
            await Shell.Current.GoToAsync("//LoginScreen");
        }
        catch (Exception ex)
        {
            ErrorMessage = ResolveErrorMessage(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        var query = value.Trim();
        var matches = query.Length == 0
            ? Enumerable.Empty<Product>()
            : _catalog.Where(p => p.Matches(query))
                      .OrderByDescending(p => p.Barcode == query)   // código exacto primero
                      .ThenBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase)
                      .Take(MaxSuggestions);

        Suggestions.ReplaceWith(matches);
        OnPropertyChanged(nameof(HasNoSuggestions));
    }

    // ── Agregar productos ────────────────────────────────────────────────────

    [RelayCommand]
    private async Task ScanAsync()
    {
        var code = await _scanner.ScanAsync();
        if (string.IsNullOrEmpty(code))
            return;

        var product = _catalog.FirstOrDefault(p => p.Barcode == code);
        if (product is null)
        {
            ErrorMessage = string.Format(T("No product with barcode {0}."), code);
            return;
        }

        AddProduct(product);
    }

    void AddProduct(Product product)
    {
        ErrorMessage = null;

        if (product.Stock <= 0)
        {
            ErrorMessage = string.Format(T("{0} is out of stock."), product.Name);
            return;
        }

        var line = Cart.FirstOrDefault(l => l.Product.Id == product.Id);
        if (line is null)
        {
            Cart.Insert(0, new CartLine(product, Recalculate, RemoveLine));
            Recalculate();
        }
        else if (line.CanIncrease)
        {
            line.IncreaseCommand.Execute(null);
        }
        else
        {
            ErrorMessage = string.Format(T("Only {0} in stock of {1}."), product.Stock, product.Name);
        }

        SearchText = string.Empty;
    }

    void RemoveLine(CartLine line)
    {
        Cart.Remove(line);
        Recalculate();
    }

    void Recalculate()
    {
        TotalText = Cart.Sum(l => l.Subtotal).ToString("C2", MoneyCulture);
        UnitsCount = Cart.Sum(l => l.Quantity);
        OnPropertyChanged(nameof(HasItems));
        OnPropertyChanged(nameof(IsCartEmpty));
        CheckoutCommand.NotifyCanExecuteChanged();
    }

    // ── Cobrar ───────────────────────────────────────────────────────────────

    bool CanCheckout() => HasItems && !IsCheckingOut;

    [RelayCommand(CanExecute = nameof(CanCheckout))]
    private async Task CheckoutAsync()
    {
        try
        {
            IsCheckingOut = true;
            ErrorMessage = null;

            var items = Cart.Select(l => new SaleItemInput(l.Product.Id, l.Quantity)).ToList();
            var sale = await _sales.CreateAsync(items);

            await _dialogs.ShowSuccessAsync(
                string.Format(T("Sale {0} saved for {1}."), sale.Folio, sale.TotalText),
                T("Sale completed"));

            await Shell.Current.GoToAsync("..");
        }
        catch (ApiException ex) when (ex.IsUnauthorized)
        {
            await Shell.Current.GoToAsync("//LoginScreen");
        }
        catch (Exception ex)
        {
            // p. ej. 409 STOCK_INSUFICIENTE si otro dispositivo vendió antes.
            ErrorMessage = ResolveErrorMessage(ex);
        }
        finally
        {
            IsCheckingOut = false;
        }
    }

    [RelayCommand]
    private Task CancelAsync() => Shell.Current.GoToAsync("..");
}
