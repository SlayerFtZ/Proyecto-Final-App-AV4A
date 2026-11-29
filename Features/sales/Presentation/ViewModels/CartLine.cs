using System.Globalization;
using AppFinalAv4A.Features.products.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppFinalAv4A.Features.sales.Presentation.ViewModels;

/// <summary>
/// Renglón del carrito. Tiene sus propios comandos (+, −, quitar) para que la plantilla
/// de la lista no necesite referenciar al ViewModel de la página.
/// </summary>
public sealed partial class CartLine : ObservableObject
{
    static readonly CultureInfo MoneyCulture = new("es-MX");

    readonly Action _changed;
    readonly Action<CartLine> _remove;

    public CartLine(Product product, Action changed, Action<CartLine> remove)
    {
        Product = product;
        _changed = changed;
        _remove = remove;
        Quantity = 1;
    }

    public Product Product { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Subtotal), nameof(SubtotalText), nameof(CanIncrease))]
    private int quantity;

    public decimal Subtotal => Product.Price * Quantity;
    public string SubtotalText => Subtotal.ToString("C2", MoneyCulture);

    /// <summary>No se puede vender más de lo que hay en stock.</summary>
    public bool CanIncrease => Quantity < Product.Stock;

    [RelayCommand]
    private void Increase()
    {
        if (!CanIncrease)
            return;
        Quantity++;
        _changed();
    }

    [RelayCommand]
    private void Decrease()
    {
        if (Quantity > 1)
        {
            Quantity--;
            _changed();
        }
        else
        {
            _remove(this);
        }
    }

    [RelayCommand]
    private void Remove() => _remove(this);
}
