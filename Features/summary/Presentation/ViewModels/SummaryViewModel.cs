using System.Collections.ObjectModel;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Core.Presentation;
using AppFinalAv4A.Features.summary.Domain.Entities;
using AppFinalAv4A.Features.Shared.Presentation.Files;
using AppFinalAv4A.Features.summary.Domain.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Features.summary.Presentation.ViewModels;

/// <summary>
/// Resumen del día con IA: genera uno nuevo (POST /api/resumen/generar) y lista
/// los últimos 10 guardados (GET /api/resumen/historial).
/// </summary>
public partial class SummaryViewModel : BaseViewModel
{
    readonly ISummaryRepository _summaries;
    readonly IFileExportService _files;

    // Evita dos operaciones a la vez (carga del historial / generación). 0 = libre, 1 = ocupado.
    int _operationInProgress;

    public SummaryViewModel(ISummaryRepository summaries, IFileExportService files, ILocalizationService loc) : base(loc)
    {
        _summaries = summaries;
        _files = files;
    }

    public ObservableCollection<SummaryHistoryItem> History { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasCurrent), nameof(HasNoCurrent))]
    private AiSummary? current;

    [ObservableProperty] private string originText = string.Empty;
    [ObservableProperty] private bool isAiOrigin;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNoHistory))]
    private bool hasLoaded;

    [ObservableProperty] private bool isRefreshing;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GenerateText), nameof(IsNotGenerating))]
    private bool isGenerating;

    public bool IsNotGenerating => !IsGenerating;
    public bool HasCurrent => Current is not null;
    public bool HasNoCurrent => Current is null;
    public bool HasNoHistory => HasLoaded && History.Count == 0;
    public string GenerateText => IsGenerating ? T("Generating...") : T("Generate summary");

    protected override string DefaultErrorMessage => T("Couldn't generate the summary.");

    // ── Comandos ─────────────────────────────────────────────────────────────

    [RelayCommand]
    private Task LoadAsync() => LoadHistoryAsync();

    [RelayCommand]
    private async Task RefreshAsync()
    {
        try { await LoadHistoryAsync(); }
        finally { IsRefreshing = false; }
    }

    [RelayCommand]
    private async Task GenerateAsync()
    {
        if (Interlocked.CompareExchange(ref _operationInProgress, 1, 0) == 1)
            return;

        try
        {
            IsGenerating = true;
            ErrorMessage = null;

            Current = await _summaries.GenerateAsync();
            IsAiOrigin = Current.Origin == SummaryOrigin.Ai;
            OriginText = IsAiOrigin
                ? T("Written by AI")
                : T("Local summary (AI unavailable)");

            // El backend guarda cada resumen: se actualiza el historial para incluirlo.
            History.ReplaceWith(await _summaries.GetHistoryAsync());
            HasLoaded = true;
            OnPropertyChanged(nameof(HasNoHistory));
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
            IsGenerating = false;
            Interlocked.Exchange(ref _operationInProgress, 0);
        }
    }

    [RelayCommand]
    private Task ExportPdfAsync() => RunExportAsync(_files, () => _summaries.GetPdfAsync());

    [RelayCommand]
    private Task GoBackAsync() => Shell.Current.GoToAsync("..");

    // ── Auxiliares ───────────────────────────────────────────────────────────

    async Task LoadHistoryAsync()
    {
        if (Interlocked.CompareExchange(ref _operationInProgress, 1, 0) == 1)
            return;

        try
        {
            IsBusy = !HasLoaded;   // spinner solo la primera vez
            ErrorMessage = null;

            History.ReplaceWith(await _summaries.GetHistoryAsync());
            HasLoaded = true;
            OnPropertyChanged(nameof(HasNoHistory));
        }
        catch (ApiException ex) when (ex.IsUnauthorized)
        {
            await Shell.Current.GoToAsync("//LoginScreen");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex is ApiException ? ResolveErrorMessage(ex) : T("Couldn't load the summary history.");
        }
        finally
        {
            IsBusy = false;
            Interlocked.Exchange(ref _operationInProgress, 0);
        }
    }
}
