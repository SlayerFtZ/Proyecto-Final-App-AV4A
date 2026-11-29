using System.Collections.ObjectModel;
using AppFinalAv4A.Core.Data;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.Shared.Presentation.Dialogs.Interfaces;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Core.Presentation;

/// <summary>
/// ViewModel genérico de lista del catálogo: cargar, buscar, editar y eliminar.
/// Lo heredan las listas de Productos, Categorías y Proveedores.
///   TItem  : class, ICatalogItem → elemento de la lista
///   TInput : class               → datos del formulario (para el repositorio)
/// (Los comandos se crean a mano porque los generadores del Toolkit no trabajan con clases genéricas.)
/// </summary>
public abstract class CatalogListViewModel<TItem, TInput> : BaseViewModel
    where TItem : class, ICatalogItem
    where TInput : class
{
    readonly ICrudRepository<TItem, TInput> _repository;
    readonly IAppDialogService _dialogs;

    List<TItem> _all = new();
    int _loadInProgress;   // 0 libre / 1 cargando (Interlocked)

    string _searchText = string.Empty;
    bool _isRefreshing;
    bool _hasLoaded;
    TItem? _selectedItem;

    protected CatalogListViewModel(
        ICrudRepository<TItem, TInput> repository,
        IAppDialogService dialogs,
        ILocalizationService localization)
        : base(localization)
    {
        _repository = repository;
        _dialogs = dialogs;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        RefreshCommand = new AsyncRelayCommand(RefreshAsync);
        NewCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync(FormRoute));
        EditCommand = new AsyncRelayCommand<TItem>(EditAsync);
        DeleteCommand = new AsyncRelayCommand<TItem>(DeleteAsync);
    }

    public ObservableCollection<TItem> Items { get; } = new();

    public IAsyncRelayCommand LoadCommand { get; }
    public IAsyncRelayCommand RefreshCommand { get; }
    public IAsyncRelayCommand NewCommand { get; }
    public IAsyncRelayCommand<TItem> EditCommand { get; }
    public IAsyncRelayCommand<TItem> DeleteCommand { get; }

    /// <summary>Ruta registrada del formulario (se navega con ?id= para editar).</summary>
    protected abstract string FormRoute { get; }

    /// <summary>Texto cuando no hay elementos.</summary>
    public abstract string EmptyText { get; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value ?? string.Empty))
                ApplyFilter();
        }
    }

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    /// <summary>Lista vacía después de cargar (para mostrar el mensaje).</summary>
    public bool IsEmpty => _hasLoaded && Items.Count == 0;

    /// <summary>Al tocar un elemento se abre su formulario.</summary>
    public TItem? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (!SetProperty(ref _selectedItem, value) || value is null)
                return;

            _ = EditAsync(value);
            // Se limpia para poder volver a tocar el mismo elemento.
            MainThread.BeginInvokeOnMainThread(() => SetProperty(ref _selectedItem, null, nameof(SelectedItem)));
        }
    }

    /// <summary>Filtro extra (Productos lo usa para el tipo). Por defecto incluye todo.</summary>
    protected virtual bool Include(TItem item) => true;

    protected void ApplyFilter()
    {
        var query = SearchText.Trim();
        var visible = _all.Where(i => Include(i) && (query.Length == 0 || i.Matches(query)));
        Items.ReplaceWith(visible);
        OnPropertyChanged(nameof(IsEmpty));
        OnFiltered();
    }

    /// <summary>Se llama después de cada filtrado (las listas concretas pueden reaccionar).</summary>
    protected virtual void OnFiltered() { }

    async Task RefreshAsync()
    {
        try { await LoadAsync(); }
        finally { IsRefreshing = false; }
    }

    async Task LoadAsync()
    {
        if (Interlocked.CompareExchange(ref _loadInProgress, 1, 0) == 1)
            return;

        try
        {
            IsBusy = !_hasLoaded;
            ErrorMessage = null;

            var items = await _repository.GetAllAsync();
            _all = items.OrderBy(i => i.DisplayName, StringComparer.CurrentCultureIgnoreCase).ToList();
            _hasLoaded = true;
            ApplyFilter();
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

    Task EditAsync(TItem? item)
        => item is null ? Task.CompletedTask : Shell.Current.GoToAsync($"{FormRoute}?id={item.Id}");

    async Task DeleteAsync(TItem? item)
    {
        if (item is null || !await _dialogs.ConfirmDeleteAsync(item.DisplayName))
            return;

        try
        {
            await _repository.DeleteAsync(item.Id);
            _all.Remove(item);
            ApplyFilter();
        }
        catch (Exception ex)
        {
            // p. ej. 409 REGISTRO_EN_USO: la categoría tiene productos.
            await _dialogs.ShowErrorAsync(ResolveErrorMessage(ex));
        }
    }
}
