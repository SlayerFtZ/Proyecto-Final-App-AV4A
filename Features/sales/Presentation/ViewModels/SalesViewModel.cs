using System.Collections.ObjectModel;
using System.Globalization;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Core.Presentation;
using AppFinalAv4A.Features.sales.Domain.Entities;
using AppFinalAv4A.Features.sales.Domain.Repositories;
using AppFinalAv4A.Features.sales.Presentation.Screens;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Features.sales.Presentation.ViewModels;

/// <summary>Pestaña Ventas: historial (hoy / todas), total del periodo y acceso a nueva venta.</summary>
public partial class SalesViewModel : BaseViewModel
{
    static readonly CultureInfo MoneyCulture = new("es-MX");

    readonly ISaleRepository _sales;
    int _loadInProgress;

    public SalesViewModel(ISaleRepository sales, ILocalizationService loc) : base(loc) => _sales = sales;

    public ObservableCollection<Sale> Sales { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsAllFilter), nameof(PeriodLabel))]
    private bool isTodayFilter = true;

    [ObservableProperty] private string periodTotalText = "$0.00";
    [ObservableProperty] private int periodCount;
    [ObservableProperty] private bool isRefreshing;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEmpty))]
    private bool hasLoaded;

    public bool IsAllFilter => !IsTodayFilter;
    public bool IsEmpty => HasLoaded && Sales.Count == 0;
    public string PeriodLabel => IsTodayFilter ? T("Sales today") : T("Recent sales");

    /// <summary>Tocar una venta abre su detalle.</summary>
    public Sale? SelectedSale
    {
        get => null;
        set
        {
            if (value is null)
                return;
            _ = Shell.Current.GoToAsync($"{nameof(SaleDetailScreen)}?id={value.Id}");
            OnPropertyChanged();
        }
    }

    protected override string DefaultErrorMessage => T("Couldn't load sales.");

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (Interlocked.CompareExchange(ref _loadInProgress, 1, 0) == 1)
            return;

        try
        {
            IsBusy = !HasLoaded;
            ErrorMessage = null;

            var date = IsTodayFilter ? DateOnly.FromDateTime(DateTime.Today) : (DateOnly?)null;
            var sales = await _sales.GetSalesAsync(date);

            Sales.ReplaceWith(sales.OrderByDescending(s => s.Date));
            PeriodCount = sales.Count;
            PeriodTotalText = sales.Sum(s => s.Total).ToString("C2", MoneyCulture);
            HasLoaded = true;
            OnPropertyChanged(nameof(IsEmpty));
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

    [RelayCommand]
    private async Task RefreshAsync()
    {
        try { await LoadAsync(); }
        finally { IsRefreshing = false; }
    }

    [RelayCommand]
    private Task SetFilterAsync(string filter)
    {
        IsTodayFilter = filter == "today";
        return LoadAsync();
    }

    [RelayCommand]
    private Task NewSaleAsync() => Shell.Current.GoToAsync(nameof(NewSaleScreen));
}
