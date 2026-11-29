using AppFinalAv4A.Core.Localization;

namespace AppFinalAv4A.Features.home.Domain.Entities;

public enum AlertSeverity
{
    Critical,
    Warning
}

/// <summary>
/// Alerta de inventario (clase base abstracta).
/// Campos privados con validación en las propiedades; las clases derivadas
/// definen gravedad, ícono y detalle (polimorfismo). La pantalla Home
/// muestra una ObservableCollection&lt;AlertItem&gt; con un solo DataTemplate.
/// </summary>
public abstract class AlertItem
{
    private int _productId;
    private string _productName = string.Empty;

    protected AlertItem(int productId, string productName)
    {
        ProductId = productId;
        ProductName = productName;
    }

    public int ProductId
    {
        get => _productId;
        private set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(ProductId), "El id del producto debe ser mayor a 0.");
            _productId = value;
        }
    }

    public string ProductName
    {
        get => _productName;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre del producto es obligatorio.", nameof(ProductName));
            _productName = value.Trim();
        }
    }

    /// <summary>Gravedad (cada tipo de alerta la define).</summary>
    public abstract AlertSeverity Severity { get; }

    /// <summary>Glifo de Material Symbols para el ícono.</summary>
    public abstract string Icon { get; }

    /// <summary>Orden en la lista: menor = más arriba. Las críticas van primero.</summary>
    public virtual int Priority => Severity == AlertSeverity.Critical ? 0 : 10;

    /// <summary>Texto de la etiqueta (Crítico / Aviso).</summary>
    public virtual string SeverityLabel => Severity == AlertSeverity.Critical
        ? LocalizationService.Instance.GetString("Critical")
        : LocalizationService.Instance.GetString("Warning");

    /// <summary>Detalle traducido, construido por cada tipo de alerta.</summary>
    public string Detail => BuildDetail(LocalizationService.Instance);

    protected abstract string BuildDetail(ILocalizationService loc);
}
