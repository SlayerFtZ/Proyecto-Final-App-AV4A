using AppFinalAv4A.Core.Data;

namespace AppFinalAv4A.Features.categories.Domain.Entities;

public sealed class Category : ICatalogItem
{
    private string _name = string.Empty;

    public Category(int id, string name, string? description)
    {
        Id = id;
        Name = name;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    public int Id { get; }

    public string Name
    {
        get => _name;
        private set => _name = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("El nombre de la categoría es obligatorio.", nameof(Name))
            : value.Trim();
    }

    public string? Description { get; }

    public string DisplayName => Name;

    public bool Matches(string query)
        => Name.Contains(query, StringComparison.CurrentCultureIgnoreCase)
           || (Description?.Contains(query, StringComparison.CurrentCultureIgnoreCase) ?? false);

    // El Picker del formulario de producto muestra ToString().
    public override string ToString() => Name;
}

/// <summary>Datos que captura el formulario de categoría.</summary>
public sealed record CategoryInput(string Name, string? Description);
