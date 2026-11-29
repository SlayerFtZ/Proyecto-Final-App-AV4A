using System.Net.Mail;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Presentation;
using AppFinalAv4A.Features.Shared.Presentation.Dialogs.Interfaces;
using AppFinalAv4A.Features.suppliers.Domain.Entities;
using AppFinalAv4A.Features.suppliers.Domain.Repositories;
using AppFinalAv4A.Features.suppliers.Presentation.Screens;

namespace AppFinalAv4A.Features.suppliers.Presentation.ViewModels;

/// <summary>Lista de proveedores (hereda la lista genérica del catálogo).</summary>
public sealed class SupplierListViewModel : CatalogListViewModel<Supplier, SupplierInput>
{
    public SupplierListViewModel(ISupplierRepository repository, IAppDialogService dialogs, ILocalizationService loc)
        : base(repository, dialogs, loc) { }

    protected override string FormRoute => nameof(SupplierFormScreen);
    public override string EmptyText => T("No suppliers yet. Tap + to add one.");
    protected override string DefaultErrorMessage => T("Couldn't load suppliers.");
}

/// <summary>Formulario de proveedor (hereda el formulario genérico).</summary>
public sealed class SupplierFormViewModel : CatalogFormViewModel<Supplier, SupplierInput>
{
    string _name = string.Empty;
    string? _phone;
    string? _email;

    public SupplierFormViewModel(ISupplierRepository repository, IAppDialogService dialogs, ILocalizationService loc)
        : base(repository, dialogs, loc) { }

    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public string? Phone { get => _phone; set => SetProperty(ref _phone, value); }
    public string? Email { get => _email; set => SetProperty(ref _email, value); }

    protected override string NewTitle => T("New supplier");
    protected override string EditTitle => T("Edit supplier");
    protected override string DeleteName => Name;
    protected override string DefaultErrorMessage => T("Couldn't save the supplier.");

    protected override void Fill(Supplier item)
    {
        Name = item.Name;
        Phone = item.Phone;
        Email = item.Email;
    }

    protected override (SupplierInput? Input, string? Error) BuildInput()
    {
        if (string.IsNullOrWhiteSpace(Name))
            return (null, T("Name is required."));

        if (!string.IsNullOrWhiteSpace(Email) && !MailAddress.TryCreate(Email.Trim(), out _))
            return (null, T("The email is not valid."));

        return (new SupplierInput(Name, Phone, Email), null);
    }
}
