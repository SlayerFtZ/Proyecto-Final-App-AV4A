using System.Collections.ObjectModel;
using System.Globalization;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Core.Presentation;
using AppFinalAv4A.Features.reports.Domain.Entities;
using AppFinalAv4A.Features.reports.Domain.Repositories;
using AppFinalAv4A.Features.Shared.Presentation.Files;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Features.reports.Presentation.ViewModels;

public enum ReportKind
{
    Categories,
    LowStock,
    Sales,
    Products
}

/// <summary>
/// Reportes con consultas JOIN del backend. Cada reporte se carga la primera vez que se abre
/// y se puede refrescar. "Ventas" tiene rango de fechas.
/// </summary>
public partial class ReportsViewModel : BaseViewModel
{
    static readonly CultureInfo MoneyCulture = new("es-MX");

    readonly IReportRepository _reports;
    readonly IFileExportService _files;
    readonly HashSet<ReportKind> _loaded = new();
    int _loadInProgress;

    public ReportsViewModel(IReportRepository reports, IFileExportService files, ILocalizationService loc) : base(loc)
    {
        _reports = reports;
        _files = files;
    }

    public ObservableCollection<CategoryTotal> CategoryTotals { get; } = new();
    public ObservableCollection<SupplierLowStockGroup> LowStockGroups { get; } = new();
    public ObservableCollection<SaleReportGroup> SaleGroups { get; } = new();
    public ObservableCollection<ProductDetailItem> Products { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCategories), nameof(IsLowStock), nameof(IsSales), nameof(IsProducts),
                              nameof(QueryDescription), nameof(CanExport))]
    private ReportKind report = ReportKind.Categories;

    [ObservableProperty] private DateTime? fromDate = DateTime.Today.AddDays(-7);
    [ObservableProperty] private DateTime? toDate = DateTime.Today;
    [ObservableProperty] private string summaryText = string.Empty;
    [ObservableProperty] private bool isRefreshing;

    public bool IsCategories => Report == ReportKind.Categories;
    public bool IsLowStock => Report == ReportKind.LowStock;
    public bool IsSales => Report == ReportKind.Sales;
    public bool IsProducts => Report == ReportKind.Products;

    /// <summary>El reporte de productos con categoría y proveedor no tiene PDF en el backend.</summary>
    public bool CanExport => Report != ReportKind.Products;

    /// <summary>Qué consulta hay detrás (para explicarlo en pantalla).</summary>
    public string QueryDescription => Report switch
    {
        ReportKind.Categories => "Categorias ⋈ Productos ⋈ DetalleVenta · GROUP BY",
        ReportKind.LowStock => "Productos ⋈ Proveedores · Stock ≤ StockMinimo",
        ReportKind.Sales => "Ventas ⋈ DetalleVenta ⋈ Productos",
        _ => "Productos ⋈ Categorias ⋈ Proveedores"
    };

    protected override string DefaultErrorMessage => T("Couldn't load the report.");

    [RelayCommand]
    private Task SelectReportAsync(string name)
    {
        if (Enum.TryParse<ReportKind>(name, out var kind))
            Report = kind;
        return LoadAsync(force: false);
    }

    [RelayCommand]
    private Task LoadCurrentAsync() => LoadAsync(force: false);

    [RelayCommand]
    private async Task RefreshAsync()
    {
        try { await LoadAsync(force: true); }
        finally { IsRefreshing = false; }
    }

    [RelayCommand]
    private Task ApplyDatesAsync()
    {
        if (FromDate > ToDate)
            (FromDate, ToDate) = (ToDate, FromDate);
        return LoadAsync(force: true);
    }

    [RelayCommand]
    private Task ExportPdfAsync()
    {
        var kind = Report;
        var from = DateOnly.FromDateTime(FromDate ?? DateTime.Today.AddDays(-7));
        var to = DateOnly.FromDateTime(ToDate ?? DateTime.Today);
        if (from > to)
            (from, to) = (to, from);

        return RunExportAsync(_files, () => kind switch
        {
            ReportKind.Categories => _reports.GetTotalsByCategoryPdfAsync(),
            ReportKind.LowStock => _reports.GetLowStockBySupplierPdfAsync(),
            _ => _reports.GetSaleDetailsPdfAsync(from, to)
        });
    }

    [RelayCommand]
    private Task GoBackAsync() => Shell.Current.GoToAsync("..");

    async Task LoadAsync(bool force)
    {
        var kind = Report;
        if (!force && _loaded.Contains(kind))
        {
            UpdateSummary();
            return;
        }

        if (Interlocked.CompareExchange(ref _loadInProgress, 1, 0) == 1)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            switch (kind)
            {
                case ReportKind.Categories:
                    CategoryTotals.ReplaceWith(await _reports.GetTotalsByCategoryAsync());
                    break;
                case ReportKind.LowStock:
                    LowStockGroups.ReplaceWith(await _reports.GetLowStockBySupplierAsync());
                    break;
                case ReportKind.Sales:
                    var from = DateOnly.FromDateTime(FromDate ?? DateTime.Today.AddDays(-7));
                    var to = DateOnly.FromDateTime(ToDate ?? DateTime.Today);
                    SaleGroups.ReplaceWith(await _reports.GetSaleDetailsAsync(from, to));
                    break;
                case ReportKind.Products:
                    Products.ReplaceWith(await _reports.GetProductDetailsAsync());
                    break;
            }

            _loaded.Add(kind);
            UpdateSummary();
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
            Interlocked.Exchange(ref _loadInProgress, 0);
        }
    }

    void UpdateSummary()
    {
        SummaryText = Report switch
        {
            ReportKind.Categories => string.Format(T("Total sold: {0} · {1} units"),
                CategoryTotals.Sum(c => c.TotalSold).ToString("C2", MoneyCulture),
                CategoryTotals.Sum(c => c.UnitsSold)),
            ReportKind.LowStock => string.Format(T("{0} products to restock from {1} suppliers"),
                LowStockGroups.Sum(g => g.Count), LowStockGroups.Count),
            ReportKind.Sales => string.Format(T("{0} sales · {1}"),
                SaleGroups.Count, SaleGroups.Sum(s => s.Total).ToString("C2", MoneyCulture)),
            _ => string.Format(T("{0} products"), Products.Count)
        };
    }
}
