using System.Collections.ObjectModel;

namespace AppFinalAv4A.Core.Presentation;

public static class CollectionExtensions
{
    /// <summary>
    /// Método genérico: reemplaza el contenido de una ObservableCollection.
    /// Se usa con varios tipos (AlertItem y TopSeller en Home).
    /// Llamar desde el hilo principal: la UI está enlazada a la colección.
    /// </summary>
    public static void ReplaceWith<T>(this ObservableCollection<T> target, IEnumerable<T> items)
    {
        target.Clear();
        foreach (var item in items)
            target.Add(item);
    }
}
