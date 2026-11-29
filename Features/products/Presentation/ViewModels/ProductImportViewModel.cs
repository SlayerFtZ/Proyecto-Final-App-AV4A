using System.Collections.ObjectModel;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Presentation;
using AppFinalAv4A.Features.categories.Domain.Repositories;
using AppFinalAv4A.Features.products.Domain.Entities;
using AppFinalAv4A.Features.products.Domain.Repositories;
using AppFinalAv4A.Features.products.Infrastructure.Import;
using AppFinalAv4A.Features.suppliers.Domain.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Features.products.Presentation.ViewModels;

/// <summary>
/// Importación de productos desde CSV.
///  - Task.Run: el archivo se interpreta en segundo plano.
///  - IProgress&lt;ImportProgress&gt;: actualiza la barra de progreso.
///  - CancellationToken: el botón Cancelar detiene la importación.
/// </summary>
public partial class ProductImportViewModel : BaseViewModel
{
    static readonly FilePickerFileType CsvTypes = new(new Dictionary<DevicePlatform, IEnumerable<string>>
    {
        [DevicePlatform.Android] = new[] { "text/csv", "text/comma-separated-values", "application/csv", "text/plain", "application/vnd.ms-excel" },
        [DevicePlatform.iOS] = new[] { "public.comma-separated-values-text", "public.plain-text" },
        [DevicePlatform.MacCatalyst] = new[] { "public.comma-separated-values-text", "public.plain-text" },
        [DevicePlatform.WinUI] = new[] { ".csv", ".txt" }
    });

    readonly IProductRepository _products;
    readonly ICategoryRepository _categories;
    readonly ISupplierRepository _suppliers;

    IReadOnlyList<ImportRow> _rows = Array.Empty<ImportRow>();
    CancellationTokenSource? _cts;

    public ProductImportViewModel(
        IProductRepository products,
        ICategoryRepository categories,
        ISupplierRepository suppliers,
        ILocalizationService loc)
        : base(loc)
    {
        _products = products;
        _categories = categories;
        _suppliers = suppliers;
    }

    public ObservableCollection<ImportRowError> Errors { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasFile))]
    [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
    private string? fileName;

    [ObservableProperty] private int validCount;
    [ObservableProperty] private int invalidCount;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotImporting))]
    [NotifyCanExecuteChangedFor(nameof(ImportCommand), nameof(PickFileCommand), nameof(CancelCommand))]
    private bool isImporting;

    [ObservableProperty] private double progress;
    [ObservableProperty] private string progressText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasResult))]
    private string? resultText;

    [ObservableProperty] private bool resultIsWarning;

    public bool HasFile => !string.IsNullOrEmpty(FileName);
    public bool IsNotImporting => !IsImporting;
    public bool HasResult => !string.IsNullOrEmpty(ResultText);
    public bool HasErrors => Errors.Count > 0;

    protected override string DefaultErrorMessage => T("Couldn't read the file.");

    // ── 1. Elegir y leer el archivo ──────────────────────────────────────────

    [RelayCommand(CanExecute = nameof(IsNotImporting))]
    private async Task PickFileAsync()
    {
        try
        {
            var file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = T("Choose a CSV file"),
                FileTypes = CsvTypes
            });
            if (file is null)
                return;

            IsBusy = true;
            ErrorMessage = null;
            ResultText = null;
            Errors.Clear();
            OnPropertyChanged(nameof(HasErrors));

            // Categorías y proveedores para traducir nombres → id.
            var categoriesTask = _categories.GetAllAsync();
            var suppliersTask = _suppliers.GetAllAsync();
            await Task.WhenAll(categoriesTask, suppliersTask);

            // Task.Run: leer e interpretar el CSV fuera del hilo de la interfaz.
            _rows = await Task.Run(async () =>
            {
                await using var stream = await file.OpenReadAsync();
                return await ProductCsvParser.ParseAsync(stream, categoriesTask.Result, suppliersTask.Result, CancellationToken.None);
            });

            FileName = file.FileName;
            ValidCount = _rows.Count(r => r.Input is not null);
            InvalidCount = _rows.Count - ValidCount;
            Progress = 0;
            ProgressText = string.Format(T("{0} rows ready to import"), _rows.Count);
        }
        catch (FormatException ex)
        {
            ErrorMessage = ex.Message;
            FileName = null;
        }
        catch (Exception ex)
        {
            ErrorMessage = ResolveErrorMessage(ex);
            FileName = null;
        }
        finally
        {
            IsBusy = false;
        }
    }

    // ── 2. Importar con progreso y cancelación ───────────────────────────────

    bool CanImport() => HasFile && !IsImporting && _rows.Count > 0;

    [RelayCommand(CanExecute = nameof(CanImport))]
    private async Task ImportAsync()
    {
        _cts = new CancellationTokenSource();
        IsImporting = true;
        ErrorMessage = null;
        ResultText = null;
        Errors.Clear();

        // Progress<T> se crea en el hilo de la UI: sus avisos llegan a ese hilo.
        var reporter = new Progress<ImportProgress>(p =>
        {
            Progress = p.Fraction;
            ProgressText = string.Format(T("{0} of {1} · {2} saved · {3} with errors"),
                                         p.Processed, p.Total, p.Inserted, p.Failed);
        });

        try
        {
            var result = await _products.ImportAsync(_rows, reporter, _cts.Token);

            Errors.ReplaceWith(result.Errors);
            OnPropertyChanged(nameof(HasErrors));

            ResultIsWarning = result.WasCancelled || result.Errors.Count > 0;
            ResultText = result.WasCancelled
                ? string.Format(T("Import cancelled. {0} products were saved before stopping."), result.Inserted)
                : string.Format(T("Done: {0} of {1} products saved."), result.Inserted, result.Total);
        }
        catch (Exception ex)
        {
            ErrorMessage = ResolveErrorMessage(ex);
        }
        finally
        {
            IsImporting = false;
            _cts.Dispose();
            _cts = null;
        }
    }

    [RelayCommand(CanExecute = nameof(IsImporting))]
    private void Cancel() => _cts?.Cancel();

    [RelayCommand]
    private Task CloseAsync()
    {
        _cts?.Cancel();
        return Shell.Current.GoToAsync("..");
    }
}
