using AppFinalAv4A.Core.Data;

namespace AppFinalAv4A.Features.suppliers.Domain.Entities;

public sealed class Supplier : ICatalogItem
{
    private string _name = string.Empty;

    public Supplier(int id, string name, string? phone, string? email)
    {
        Id = id;
        Name = name;
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
    }

    public int Id { get; }

    public string Name
    {
        get => _name;
        private set => _name = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("El nombre del proveedor es obligatorio.", nameof(Name))
            : value.Trim();
    }

    public string? Phone { get; }

    public string? Email { get; }

    public string DisplayName => Name;

    /// <summary>Teléfono y correo en una línea para la lista.</summary>
    public string ContactInfo => string.Join(" · ", new[] { Phone, Email }.Where(s => !string.IsNullOrEmpty(s)));

    public bool Matches(string query)
        => Name.Contains(query, StringComparison.CurrentCultureIgnoreCase)
           || (Phone?.Contains(query, StringComparison.CurrentCultureIgnoreCase) ?? false)
           || (Email?.Contains(query, StringComparison.CurrentCultureIgnoreCase) ?? false);

    public override string ToString() => Name;
}

/// <summary>Datos que captura el formulario de proveedor.</summary>
public sealed record SupplierInput(string Name, string? Phone, string? Email);
