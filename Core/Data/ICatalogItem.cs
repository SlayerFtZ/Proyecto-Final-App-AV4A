namespace AppFinalAv4A.Core.Data;

/// <summary>
/// Elemento del catálogo (producto, categoría o proveedor).
/// Permite que la lista genérica busque y navegue sin conocer el tipo concreto.
/// </summary>
public interface ICatalogItem
{
    int Id { get; }

    string DisplayName { get; }

    /// <summary>¿Coincide con el texto de búsqueda? (ya viene en minúsculas y sin espacios extra)</summary>
    bool Matches(string query);
}
