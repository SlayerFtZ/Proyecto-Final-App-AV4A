using System.Collections.ObjectModel;
using System.Globalization;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Core.Presentation;
using AppFinalAv4A.Features.auth.Domain.Entities;
using AppFinalAv4A.Features.auth.Domain.Repositories;
using AppFinalAv4A.Features.home.Domain.Entities;
using AppFinalAv4A.Features.home.Domain.Repositories;
using AppFinalAv4A.Features.products.Domain.Repositories;
using AppFinalAv4A.Features.products.Presentation.Screens;
using AppFinalAv4A.Features.Shared.Presentation.Dialogs.Interfaces;
using AppFinalAv4A.Features.Shared.Presentation.Scanner;
using AppFinalAv4A.Features.Shared.Presentation.Screens;
using AppFinalAv4A.Features.sales.Presentation.Screens;
using AppFinalAv4A.Features.reports.Presentation.Screens;
using AppFinalAv4A.Features.summary.Presentation.Screens;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Features.home.Presentation.ViewModels;

public partial class HomeViewModel : BaseViewModel
{
    const int CollapsedAlertCount = 3;
    static readonly CultureInfo MoneyCulture = new("es-MX");

    readonly IHomeRepository _homeRepository;
    readonly IAuthRepository _authRepository;
    readonly IProductRepository _products;
    readonly IBarcodeScannerService _scanner;
    readonly IAppDialogService _dialogs;

    // Recurso compartido: evita dos cargas a la vez (OnAppearing + "jalar para refrescar").
    // 0 = libre, 1 = cargando. Se modifica solo con Interlocked.
    int _loadInProgress;

    IReadOnlyList<AlertItem> _allAlerts = Array.Empty<AlertItem>();

    public HomeViewModel(
        IHomeRepository homeRepository,
        IAuthRepository authRepository,
        IProductRepository products,
        IBarcodeScannerService scanner,
        IAppDialogService dialogs,
        ILocalizationService localization)
        : base(localization)
    {
        _homeRepository = homeRepository;
        _authRepository = authRepository;
        _products = products;
        _scanner = scanner;
        _dialogs = dialogs;
    }

    /// <summary>Alertas visibles (polimórficas: OutOfStock / LowStock / Expiry).</summary>
    public ObservableCollection<AlertItem> Alerts { get; } = new();

    public ObservableCollection<TopSeller> TopSellers { get; } = new();

    [ObservableProperty] private string todayText = string.Empty;
    [ObservableProperty] private string greeting = string.Empty;
    [ObservableProperty] private string initials = string.Empty;
    [ObservableProperty] private string? pictureUrl;

    [ObservableProperty] private string revenueText = "$0.00";
    [ObservableProperty] private long salesCount;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasAlerts), nameof(HasNoAlerts), nameof(HasMoreAlerts))]
    private int alertsCount;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNoAlerts), nameof(HasNoTopSellers))]
    private bool hasLoaded;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SeeAllText))]
    private bool showAllAlerts;

    [ObservableProperty] private bool isRefreshing;

    public bool HasAlerts => AlertsCount > 0;
    public bool HasNoAlerts => HasLoaded && AlertsCount == 0;
    public bool HasMoreAlerts => AlertsCount > CollapsedAlertCount;
    public bool HasTopSellers => TopSellers.Count > 0;
    public bool HasNoTopSellers => HasLoaded && TopSellers.Count == 0;
    public string SeeAllText => ShowAllAlerts ? T("Show less") : T("See all");

    protected override string DefaultErrorMessage => T("Couldn't load today's summary.");

    // ── Carga ────────────────────────────────────────────────────────────────

    [RelayCommand]
    private Task LoadAsync() => LoadSummaryAsync();

    [RelayCommand]
    private async Task RefreshAsync()
    {
        try
        {
            await LoadSummaryAsync();
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    async Task LoadSummaryAsync()
    {
        // Si ya hay una carga en curso, no se lanza otra.
        if (Interlocked.CompareExchange(ref _loadInProgress, 1, 0) == 1)
            return;

        try
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                IsBusy = !HasLoaded;   // spinner solo la primera vez
                ErrorMessage = null;
            });

            var session = await _authRepository.GetCurrentSessionAsync().ConfigureAwait(false);
            if (session is null)
            {
                await GoToLoginAsync();
                return;
            }

            // async/await: la petición HTTP no congela la interfaz.
            var summary = await _homeRepository.GetDaySummaryAsync().ConfigureAwait(false);

            // Después de ConfigureAwait(false) seguimos en un hilo de fondo:
            // la UI y las colecciones enlazadas solo se tocan desde el hilo principal.
            await MainThread.InvokeOnMainThreadAsync(() => Apply(session, summary));
        }
        catch (ApiException ex) when (ex.IsUnauthorized)
        {
            await _authRepository.SingOutAsync();
            await GoToLoginAsync();
        }
        catch (Exception ex)
        {
            await MainThread.InvokeOnMainThreadAsync(() => ErrorMessage = ResolveErrorMessage(ex));
        }
        finally
        {
            await MainThread.InvokeOnMainThreadAsync(() => IsBusy = false);
            Interlocked.Exchange(ref _loadInProgress, 0);
        }
    }

    void Apply(AuthGoogle session, DaySummary summary)
    {
        var culture = Localization.CurrentCulture;
        var firstName = (session.Name ?? session.Email).Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()
                        ?? session.Email;

        TodayText = FormatToday(culture);
        Greeting = string.Format(T("Hello, {0}"), firstName);
        Initials = BuildInitials(session.Name ?? session.Email);
        PictureUrl = session.PictureProfileUrl;

        RevenueText = summary.Revenue.ToString("C2", MoneyCulture);
        SalesCount = summary.SalesCount;

        _allAlerts = summary.Alerts;
        AlertsCount = _allAlerts.Count;
        ApplyVisibleAlerts();

        TopSellers.ReplaceWith(summary.TopSellers);
        OnPropertyChanged(nameof(HasTopSellers));
        OnPropertyChanged(nameof(HasNoTopSellers));
        OnPropertyChanged(nameof(SeeAllText));

        HasLoaded = true;
    }

    void ApplyVisibleAlerts()
    {
        var visible = ShowAllAlerts ? _allAlerts : _allAlerts.Take(CollapsedAlertCount);
        Alerts.ReplaceWith(visible);
    }

    // ── Acciones ─────────────────────────────────────────────────────────────

    [RelayCommand]
    private void ToggleAlerts()
    {
        ShowAllAlerts = !ShowAllAlerts;
        ApplyVisibleAlerts();
    }

    [RelayCommand]
    private Task OpenNewSaleAsync() => Shell.Current.GoToAsync(nameof(NewSaleScreen));

    [RelayCommand]
    private Task OpenProductsAsync() => Shell.Current.GoToAsync("//ProductsScreen");

    [RelayCommand]
    private Task OpenProfileAsync() => Shell.Current.GoToAsync("//ProfileScreen");

    // Lee un código de barras: si el producto existe abre su ficha; si no, abre el formulario
    // de producto nuevo con el código ya escrito (ProductFormScreen?barcode=...).
    [RelayCommand]
    private async Task OpenScannerAsync()
    {
        var code = await _scanner.ScanAsync();
        if (string.IsNullOrEmpty(code))
            return;

        try
        {
            var products = await _products.GetAllAsync();
            var found = products.FirstOrDefault(p => p.Barcode == code);

            await (found is null
                ? Shell.Current.GoToAsync($"{nameof(ProductFormScreen)}?barcode={Uri.EscapeDataString(code)}")
                : Shell.Current.GoToAsync($"{nameof(ProductFormScreen)}?id={found.Id}"));
        }
        catch (ApiException ex) when (ex.IsUnauthorized)
        {
            await _authRepository.SingOutAsync();
            await GoToLoginAsync();
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync(ex is ApiException ? ResolveErrorMessage(ex) : T("Couldn't look up the product."));
        }
    }

    [RelayCommand]
    private Task OpenReportsAsync() => Shell.Current.GoToAsync(nameof(ReportsScreen));

    [RelayCommand]
    private Task OpenSummaryAsync() => Shell.Current.GoToAsync(nameof(SummaryScreen));

    // ── Auxiliares ───────────────────────────────────────────────────────────

    static Task GoToLoginAsync()
        => MainThread.InvokeOnMainThreadAsync(() => Shell.Current.GoToAsync("//LoginScreen"));

    static string FormatToday(CultureInfo culture)
    {
        var pattern = culture.TwoLetterISOLanguageName == "es" ? "dddd, d 'de' MMMM" : "dddd, MMMM d";
        var text = DateTime.Now.ToString(pattern, culture);
        return text.Length > 0 ? char.ToUpper(text[0], culture) + text[1..] : text;
    }

    static string BuildInitials(string text)
    {
        var parts = text.Split(new[] { ' ', '@', '.' }, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => "?",
            1 => parts[0][..1].ToUpperInvariant(),
            _ => (parts[0][..1] + parts[1][..1]).ToUpperInvariant()
        };
    }
}
