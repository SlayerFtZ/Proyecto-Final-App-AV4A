using AppFinalAv4A.Core.Data;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.Shared.Presentation.Dialogs.Interfaces;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Core.Presentation;

/// <summary>
/// ViewModel genérico de formulario (crear / editar / eliminar).
/// Recibe el parámetro de navegación "id": si viene, edita; si no, crea.
/// Cada formulario concreto solo llena sus campos y arma el TInput.
/// </summary>
public abstract class CatalogFormViewModel<TItem, TInput> : BaseViewModel, IQueryAttributable
    where TItem : class, ICatalogItem
    where TInput : class
{
    readonly ICrudRepository<TItem, TInput> _repository;

    int? _editId;
    bool _loaded;
    bool _isSaving;

    protected CatalogFormViewModel(
        ICrudRepository<TItem, TInput> repository,
        IAppDialogService dialogs,
        ILocalizationService localization)
        : base(localization)
    {
        _repository = repository;
        Dialogs = dialogs;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync);
        CancelCommand = new AsyncRelayCommand(() => Shell.Current.GoToAsync(".."));
    }

    protected IAppDialogService Dialogs { get; }

    public IAsyncRelayCommand LoadCommand { get; }
    public IAsyncRelayCommand SaveCommand { get; }
    public IAsyncRelayCommand DeleteCommand { get; }
    public IAsyncRelayCommand CancelCommand { get; }

    public bool IsEditing => _editId.HasValue;

    public bool IsSaving
    {
        get => _isSaving;
        private set
        {
            if (SetProperty(ref _isSaving, value))
                OnPropertyChanged(nameof(IsNotSaving));
        }
    }

    public bool IsNotSaving => !IsSaving;

    public string Title => IsEditing ? EditTitle : NewTitle;

    protected abstract string NewTitle { get; }
    protected abstract string EditTitle { get; }

    /// <summary>Copia la entidad a los campos del formulario.</summary>
    protected abstract void Fill(TItem item);

    /// <summary>Valida los campos y arma el TInput; si algo falla devuelve el mensaje.</summary>
    protected abstract (TInput? Input, string? Error) BuildInput();

    /// <summary>Datos auxiliares (p. ej. listas de categorías y proveedores).</summary>
    protected virtual Task LoadExtrasAsync() => Task.CompletedTask;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _editId = query.TryGetValue("id", out var value) && int.TryParse(value?.ToString(), out var id) ? id : null;
        OnPropertyChanged(nameof(IsEditing));
        OnPropertyChanged(nameof(Title));
        OnQuery(query);
    }

    /// <summary>Otros parámetros de navegación (p. ej. ?barcode= al crear desde el escáner).</summary>
    protected virtual void OnQuery(IDictionary<string, object> query) { }

    async Task LoadAsync()
    {
        if (_loaded)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            await LoadExtrasAsync();

            if (_editId is { } id)
                Fill(await _repository.GetByIdAsync(id));

            _loaded = true;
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

    async Task SaveAsync()
    {
        if (IsSaving)
            return;

        var (input, error) = BuildInput();
        if (input is null)
        {
            ErrorMessage = error;
            return;
        }

        try
        {
            IsSaving = true;
            ErrorMessage = null;

            if (_editId is { } id)
                await _repository.UpdateAsync(id, input);
            else
                await _repository.CreateAsync(input);

            await Shell.Current.GoToAsync("..");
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
            IsSaving = false;
        }
    }

    async Task DeleteAsync()
    {
        if (_editId is not { } id || IsSaving)
            return;

        if (!await Dialogs.ConfirmDeleteAsync(DeleteName))
            return;

        try
        {
            IsSaving = true;
            await _repository.DeleteAsync(id);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = ResolveErrorMessage(ex);
        }
        finally
        {
            IsSaving = false;
        }
    }

    /// <summary>Nombre que se muestra al confirmar la eliminación.</summary>
    protected abstract string DeleteName { get; }

    // ── Validaciones de uso común ────────────────────────────────────────────

    protected static bool TryParseDecimal(string? text, out decimal value)
        => decimal.TryParse(text?.Replace(',', '.'), System.Globalization.NumberStyles.Number,
                            System.Globalization.CultureInfo.InvariantCulture, out value);

    protected static bool TryParseInt(string? text, out int value)
        => int.TryParse(text, out value);
}
