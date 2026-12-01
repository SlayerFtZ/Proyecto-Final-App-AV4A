using System.Collections.ObjectModel;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Presentation;
using AppFinalAv4A.Features.sales.Domain.Entities;
using AppFinalAv4A.Features.sales.Domain.Repositories;
using AppFinalAv4A.Features.Shared.Presentation.Files;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Features.sales.Presentation.ViewModels;

/// <summary>Detalle de una venta. Recibe el parámetro de navegación "id".</summary>
public partial class SaleDetailViewModel : BaseViewModel, IQueryAttributable
{
    readonly ISaleRepository _sales;
    readonly IFileExportService _files;
    int _saleId;

    public SaleDetailViewModel(ISaleRepository sales, IFileExportService files, ILocalizationService loc) : base(loc)
    {
        _sales = sales;
        _files = files;
    }

    public ObservableCollection<SaleLine> Lines { get; } = new();

    [ObservableProperty] private string title = string.Empty;
    [ObservableProperty] private string dateText = string.Empty;
    [ObservableProperty] private string totalText = string.Empty;
    [ObservableProperty] private int unitsCount;

    protected override string DefaultErrorMessage => T("Couldn't load the sale.");

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var value) && int.TryParse(value?.ToString(), out var id))
            _saleId = id;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (_saleId <= 0)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var sale = await _sales.GetByIdAsync(_saleId);
            Title = string.Format(T("Sale {0}"), sale.Folio);
            DateText = sale.DateText;
            TotalText = sale.TotalText;
            UnitsCount = sale.UnitsCount;
            Lines.ReplaceWith(sale.Lines);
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

    [RelayCommand]
    private Task ExportPdfAsync()
        => _saleId > 0 ? RunExportAsync(_files, () => _sales.GetTicketPdfAsync(_saleId)) : Task.CompletedTask;

    [RelayCommand]
    private Task GoBackAsync() => Shell.Current.GoToAsync("..");
}
