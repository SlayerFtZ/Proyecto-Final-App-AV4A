using System.Collections.ObjectModel;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Presentation;
using AppFinalAv4A.Features.categories.Domain.Entities;
using AppFinalAv4A.Features.categories.Domain.Repositories;
using AppFinalAv4A.Features.products.Domain.Entities;
using AppFinalAv4A.Features.products.Domain.Repositories;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.scanner.Domain.Entities;
using AppFinalAv4A.Features.scanner.Domain.Repositories;
using AppFinalAv4A.Features.scanner.Presentation.Services;
using AppFinalAv4A.Features.Shared.Presentation.Dialogs.Interfaces;
using AppFinalAv4A.Features.Shared.Presentation.Scanner;
using AppFinalAv4A.Features.suppliers.Domain.Entities;
using AppFinalAv4A.Features.suppliers.Domain.Repositories;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Features.products.Presentation.ViewModels;

/// <summary>
/// Formulario de producto (hereda el formulario genérico). Muestra el campo propio
/// del tipo elegido: caducidad (Perecedero), garantía (Electrónico) o talla (Ropa).
/// </summary>
public sealed class ProductFormViewModel : CatalogFormViewModel<Product, ProductInput>
{
    readonly ICategoryRepository _categories;
    readonly ISupplierRepository _suppliers;
    readonly IBarcodeScannerService _scanner;
    readonly IScannerRepository _vision;
    readonly IPhotoService _photos;

    ProductType _type = ProductType.Perishable;
    bool _isAnalyzing;
    string _barcode = string.Empty;
    string _name = string.Empty;
    string? _description;
    string _price = string.Empty;
    string _stock = "0";
    string _minimumStock = "5";
    DateTime? _expirationDate = DateTime.Today.AddDays(30);
    string _warrantyMonths = "12";
    string? _size;
    Category? _selectedCategory;
    Supplier? _selectedSupplier;

    public ProductFormViewModel(
        IProductRepository repository,
        ICategoryRepository categories,
        ISupplierRepository suppliers,
        IBarcodeScannerService scanner,
        IScannerRepository vision,
        IPhotoService photos,
        IAppDialogService dialogs,
        ILocalizationService loc)
        : base(repository, dialogs, loc)
    {
        _categories = categories;
        _suppliers = suppliers;
        _scanner = scanner;
        _vision = vision;
        _photos = photos;
        SelectTypeCommand = new RelayCommand<string>(SelectType);
        ScanBarcodeCommand = new AsyncRelayCommand(ScanBarcodeAsync);
        AnalyzePhotoCommand = new AsyncRelayCommand(AnalyzePhotoAsync);
    }

    /// <summary>Lee el código con la cámara y llena el campo.</summary>
    public IAsyncRelayCommand ScanBarcodeCommand { get; }

    async Task ScanBarcodeAsync()
    {
        var code = await _scanner.ScanAsync();
        if (!string.IsNullOrEmpty(code))
            Barcode = code;
    }

    /// <summary>Toma una foto y rellena el formulario con la sugerencia de la IA de visión.</summary>
    public IAsyncRelayCommand AnalyzePhotoCommand { get; }

    public bool IsAnalyzing
    {
        get => _isAnalyzing;
        private set
        {
            if (SetProperty(ref _isAnalyzing, value))
            {
                OnPropertyChanged(nameof(IsNotAnalyzing));
                OnPropertyChanged(nameof(AnalyzeText));
            }
        }
    }

    public bool IsNotAnalyzing => !IsAnalyzing;
    public string AnalyzeText => IsAnalyzing ? T("Analyzing photo...") : T("Fill in with AI from a photo");

    async Task AnalyzePhotoAsync()
    {
        if (IsAnalyzing)
            return;

        try
        {
            var photo = await _photos.TakePhotoAsync();
            if (photo is null)
                return;   // el usuario canceló

            IsAnalyzing = true;
            ErrorMessage = null;

            var suggestion = await _vision.AnalyzePhotoAsync(photo);
            if (!suggestion.HasData)
            {
                ErrorMessage = T("The AI couldn't recognize the product. Try another photo.");
                return;
            }
            ApplySuggestion(suggestion);
        }
        catch (PermissionException)
        {
            ErrorMessage = T("Allow camera access in your phone settings to take photos.");
        }
        catch (ApiException ex) when (ex.IsUnauthorized)
        {
            await Shell.Current.GoToAsync("//LoginScreen");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex is ApiException ? ResolveErrorMessage(ex) : T("Couldn't analyze the photo.");
        }
        finally
        {
            IsAnalyzing = false;
        }
    }

    void ApplySuggestion(ProductSuggestion suggestion)
    {
        if (suggestion.Name is not null)
            Name = suggestion.Name;
        if (suggestion.Description is not null)
            Description = suggestion.Description;
        if (suggestion.Type is { } type)
            SelectType(type.ToString());
        if (suggestion.CategoryId is { } categoryId
            && Categories.FirstOrDefault(c => c.Id == categoryId) is { } category)
            SelectedCategory = category;
    }

    // Llega desde la búsqueda: ProductFormScreen?barcode=7501...
    protected override void OnQuery(IDictionary<string, object> query)
    {
        if (!IsEditing && query.TryGetValue("barcode", out var value) && value?.ToString() is { Length: > 0 } code)
            Barcode = Uri.UnescapeDataString(code);
    }

    public ObservableCollection<Category> Categories { get; } = new();
    public ObservableCollection<Supplier> Suppliers { get; } = new();

    public IRelayCommand<string> SelectTypeCommand { get; }

    public bool IsPerishable => _type == ProductType.Perishable;
    public bool IsElectronic => _type == ProductType.Electronic;
    public bool IsClothing => _type == ProductType.Clothing;

    public string Barcode { get => _barcode; set => SetProperty(ref _barcode, value); }
    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public string? Description { get => _description; set => SetProperty(ref _description, value); }
    public string Price { get => _price; set => SetProperty(ref _price, value); }
    public string Stock { get => _stock; set => SetProperty(ref _stock, value); }
    public string MinimumStock { get => _minimumStock; set => SetProperty(ref _minimumStock, value); }
    public DateTime? ExpirationDate { get => _expirationDate; set => SetProperty(ref _expirationDate, value); }
    public string WarrantyMonths { get => _warrantyMonths; set => SetProperty(ref _warrantyMonths, value); }
    public string? Size { get => _size; set => SetProperty(ref _size, value); }
    public Category? SelectedCategory { get => _selectedCategory; set => SetProperty(ref _selectedCategory, value); }
    public Supplier? SelectedSupplier { get => _selectedSupplier; set => SetProperty(ref _selectedSupplier, value); }

    /// <summary>Sin categorías o proveedores no se puede crear un producto.</summary>
    public bool IsMissingCatalog => Categories.Count == 0 || Suppliers.Count == 0;

    protected override string NewTitle => T("New product");
    protected override string EditTitle => T("Edit product");
    protected override string DeleteName => Name;
    protected override string DefaultErrorMessage => T("Couldn't save the product.");

    void SelectType(string? name)
    {
        if (!Enum.TryParse<ProductType>(name, out var type))
            return;

        _type = type;
        OnPropertyChanged(nameof(IsPerishable));
        OnPropertyChanged(nameof(IsElectronic));
        OnPropertyChanged(nameof(IsClothing));
    }

    protected override async Task LoadExtrasAsync()
    {
        // Las dos listas se piden en paralelo.
        var categoriesTask = _categories.GetAllAsync();
        var suppliersTask = _suppliers.GetAllAsync();
        await Task.WhenAll(categoriesTask, suppliersTask);

        Categories.ReplaceWith(categoriesTask.Result.OrderBy(c => c.Name));
        Suppliers.ReplaceWith(suppliersTask.Result.OrderBy(s => s.Name));
        OnPropertyChanged(nameof(IsMissingCatalog));

        // Al crear, se preselecciona la primera opción.
        SelectedCategory ??= Categories.FirstOrDefault();
        SelectedSupplier ??= Suppliers.FirstOrDefault();
    }

    protected override void Fill(Product item)
    {
        SelectType(item.Type.ToString());
        Barcode = item.Barcode;
        Name = item.Name;
        Description = item.Description;
        Price = item.Price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        Stock = item.Stock.ToString();
        MinimumStock = item.MinimumStock.ToString();
        SelectedCategory = Categories.FirstOrDefault(c => c.Id == item.CategoryId);
        SelectedSupplier = Suppliers.FirstOrDefault(s => s.Id == item.SupplierId);

        // Dato propio de cada clase derivada.
        switch (item)
        {
            case PerishableProduct p:
                ExpirationDate = p.ExpirationDate.ToDateTime(TimeOnly.MinValue);
                break;
            case ElectronicProduct e:
                WarrantyMonths = e.WarrantyMonths.ToString();
                break;
            case ClothingProduct c:
                Size = c.Size;
                break;
        }
    }

    protected override (ProductInput? Input, string? Error) BuildInput()
    {
        if (string.IsNullOrWhiteSpace(Barcode) || Barcode.Trim().Length is < 8 or > 14 || !Barcode.Trim().All(char.IsDigit))
            return (null, T("The barcode must have 8 to 14 digits."));
        if (string.IsNullOrWhiteSpace(Name))
            return (null, T("Name is required."));
        if (!TryParseDecimal(Price, out var price) || price <= 0)
            return (null, T("Enter a price greater than 0."));
        if (!TryParseInt(Stock, out var stock) || stock < 0)
            return (null, T("Stock must be 0 or more."));
        if (!TryParseInt(MinimumStock, out var minimum) || minimum < 0)
            return (null, T("Minimum stock must be 0 or more."));
        if (SelectedCategory is null || SelectedSupplier is null)
            return (null, T("Choose a category and a supplier."));

        DateOnly? expiration = null;
        int? warranty = null;
        string? size = null;

        switch (_type)
        {
            case ProductType.Perishable:
                if (ExpirationDate is not { } date)
                    return (null, T("Choose the expiration date."));
                expiration = DateOnly.FromDateTime(date);
                break;
            case ProductType.Electronic:
                if (!TryParseInt(WarrantyMonths, out var months) || months < 0)
                    return (null, T("Warranty months must be 0 or more."));
                warranty = months;
                break;
            case ProductType.Clothing:
                if (string.IsNullOrWhiteSpace(Size))
                    return (null, T("Size is required."));
                size = Size.Trim();
                break;
        }

        return (new ProductInput(_type, Barcode.Trim(), Name, Description, price, stock, minimum,
                                 SelectedCategory.Id, SelectedSupplier.Id, expiration, warranty, size), null);
    }
}
