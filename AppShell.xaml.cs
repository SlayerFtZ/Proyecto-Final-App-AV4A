using AppFinalAv4A.Features.Language.Screens;
using AppFinalAv4A.Features.Shared.Presentation.Screens;
using AppFinalAv4A.Features.products.Presentation.Screens;
using AppFinalAv4A.Features.categories.Presentation.Screens;
using AppFinalAv4A.Features.suppliers.Presentation.Screens;
using AppFinalAv4A.Features.sales.Presentation.Screens;
using AppFinalAv4A.Features.reports.Presentation.Screens;
using AppFinalAv4A.Features.summary.Presentation.Screens;
using AppFinalAv4A.Features.Shared.Presentation.Screens;

namespace AppFinalAv4A;

public partial class AppShell : Shell
{
	public AppShell()
{
    InitializeComponent();
    Routing.RegisterRoute(nameof(LanguageScreen), typeof(LanguageScreen));
    // Pantalla con parámetro de navegación: ComingSoonScreen?feature=...
    Routing.RegisterRoute(nameof(ComingSoonScreen), typeof(ComingSoonScreen));

    // Catálogo: formularios reciben ?id= para editar (sin id = nuevo)
    Routing.RegisterRoute(nameof(ProductFormScreen), typeof(ProductFormScreen));
    Routing.RegisterRoute(nameof(CategoryFormScreen), typeof(CategoryFormScreen));
    Routing.RegisterRoute(nameof(SupplierFormScreen), typeof(SupplierFormScreen));
    Routing.RegisterRoute(nameof(ProductImportScreen), typeof(ProductImportScreen));

    // Ventas: nueva venta y detalle (?id=)
    Routing.RegisterRoute(nameof(NewSaleScreen), typeof(NewSaleScreen));
    Routing.RegisterRoute(nameof(SaleDetailScreen), typeof(SaleDetailScreen));

    // Reportes con JOIN
    Routing.RegisterRoute(nameof(ReportsScreen), typeof(ReportsScreen));
    // Resumen del día con IA + historial
    Routing.RegisterRoute(nameof(SummaryScreen), typeof(SummaryScreen));
    // Vista previa de PDF (?file= se pasa como objeto)
    Routing.RegisterRoute(nameof(PdfPreviewScreen), typeof(PdfPreviewScreen));
}
}
