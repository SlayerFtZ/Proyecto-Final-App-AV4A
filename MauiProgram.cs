using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using AppFinalAv4A.Features.auth.Domain.Datasource;
using AppFinalAv4A.Features.auth.Domain.Repositories;
using AppFinalAv4A.Features.auth.Infrastructure.Datasource;
using AppFinalAv4A.Features.auth.Infrastructure.Repositories;
using AppFinalAv4A.Features.auth.Service;
using AppFinalAv4A.Features.auth.Presentation.Screens;
using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Features.Language.Screens;
using FastPopups;
using FastPopups;
using AppFinalAv4A.Features.Shared.Presentation.Dialogs.Interfaces;
using AppFinalAv4A.Features.Shared.Presentation.Dialogs.Services;
using SkiaSharp.Views.Maui.Controls.Hosting;
using ZXing.Net.Maui.Controls;
using AppFinalAv4A.Features.Shared.Presentation.Scanner;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.home.Domain.Datasource;
using AppFinalAv4A.Features.home.Domain.Repositories;
using AppFinalAv4A.Features.home.Infrastructure.Datasource;
using AppFinalAv4A.Features.home.Infrastructure.Repositories;
using AppFinalAv4A.Features.home.Presentation.Screens;
using AppFinalAv4A.Features.home.Presentation.ViewModels;
using AppFinalAv4A.Features.products.Presentation.Screens;
using AppFinalAv4A.Features.products.Presentation.ViewModels;
using AppFinalAv4A.Features.products.Domain.Repositories;
using AppFinalAv4A.Features.products.Infrastructure.Repositories;
using AppFinalAv4A.Features.categories.Domain.Repositories;
using AppFinalAv4A.Features.categories.Infrastructure.Repositories;
using AppFinalAv4A.Features.categories.Presentation.Screens;
using AppFinalAv4A.Features.categories.Presentation.ViewModels;
using AppFinalAv4A.Features.suppliers.Domain.Repositories;
using AppFinalAv4A.Features.suppliers.Infrastructure.Repositories;
using AppFinalAv4A.Features.suppliers.Presentation.Screens;
using AppFinalAv4A.Features.suppliers.Presentation.ViewModels;
using AppFinalAv4A.Features.sales.Presentation.Screens;
using AppFinalAv4A.Features.sales.Presentation.ViewModels;
using AppFinalAv4A.Features.sales.Domain.Repositories;
using AppFinalAv4A.Features.sales.Infrastructure.Repositories;
using AppFinalAv4A.Features.reports.Domain.Repositories;
using AppFinalAv4A.Features.reports.Infrastructure.Repositories;
using AppFinalAv4A.Features.reports.Presentation.Screens;
using AppFinalAv4A.Features.reports.Presentation.ViewModels;
using AppFinalAv4A.Features.Shared.Presentation.Files;
using AppFinalAv4A.Features.scanner.Domain.Repositories;
using AppFinalAv4A.Features.scanner.Infrastructure.Repositories;
using AppFinalAv4A.Features.scanner.Presentation.Services;
using AppFinalAv4A.Features.summary.Domain.Repositories;
using AppFinalAv4A.Features.summary.Infrastructure.Repositories;
using AppFinalAv4A.Features.summary.Presentation.Screens;
using AppFinalAv4A.Features.summary.Presentation.ViewModels;
using AppFinalAv4A.Features.Shared.Presentation.Screens;
using AppFinalAv4A.Features.Shared.Presentation.ViewModels;
namespace AppFinalAv4A;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder


	.UseMauiApp<App>()
 	.UseSkiaSharp()
	.AddPopups()
	.UseMauiCommunityToolkit()
	.UseBarcodeReader()
	.ConfigureFonts(fonts =>
	{
		fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
		fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
		fonts.AddFont("MaterialSymbolsOutlined.ttf", "MaterialSymbols");
	});

#if DEBUG
		builder.Logging.AddDebug();
#endif
		builder.Services.AddSingleton<ILocalizationService>(LocalizationService.Instance);
		builder.Services.AddSingleton<HttpClient>();
		builder.Services.AddSingleton<TokenStorageService>();

		// API (backend Spring Boot)
		builder.Services.AddSingleton<IAccessTokenProvider, AccessTokenProvider>();
		builder.Services.AddSingleton<IApiClient, ApiClient>();

		builder.Services.AddSingleton<IAuthDataSource, AuthDataSourceImpl>();
		builder.Services.AddSingleton<IAuthRepository, AuthRepositoryImpl>();
		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<LoginScreen>();
		builder.Services.AddTransient<ProfileViewModel>();
		builder.Services.AddTransient<ProfileScreen>();
		builder.Services.AddTransient<LanguageViewModel>();
		builder.Services.AddTransient<LanguageScreen>();

		// Home
		builder.Services.AddSingleton<IHomeDataSource, HomeDataSourceImpl>();
		builder.Services.AddSingleton<IHomeRepository, HomeRepositoryImpl>();
		builder.Services.AddTransient<HomeViewModel>();
		builder.Services.AddTransient<HomeScreen>();

		// Catálogo: productos, categorías y proveedores
		builder.Services.AddSingleton<IProductRepository, ProductRepositoryImpl>();
		builder.Services.AddSingleton<ICategoryRepository, CategoryRepositoryImpl>();
		builder.Services.AddSingleton<ISupplierRepository, SupplierRepositoryImpl>();
		builder.Services.AddTransient<ProductListViewModel>();
		builder.Services.AddTransient<CategoryListViewModel>();
		builder.Services.AddTransient<SupplierListViewModel>();
		builder.Services.AddTransient<CatalogViewModel>();
		builder.Services.AddTransient<ProductsScreen>();
		builder.Services.AddTransient<ProductFormViewModel>();
		builder.Services.AddTransient<ProductFormScreen>();
		builder.Services.AddTransient<CategoryFormViewModel>();
		builder.Services.AddTransient<CategoryFormScreen>();
		builder.Services.AddTransient<SupplierFormViewModel>();
		builder.Services.AddTransient<SupplierFormScreen>();
		builder.Services.AddTransient<ProductImportViewModel>();
		builder.Services.AddTransient<ProductImportScreen>();

		// Ventas
		builder.Services.AddSingleton<ISaleRepository, SaleRepositoryImpl>();
		builder.Services.AddTransient<SalesViewModel>();
		builder.Services.AddTransient<SalesScreen>();
		builder.Services.AddTransient<NewSaleViewModel>();
		builder.Services.AddTransient<NewSaleScreen>();
		builder.Services.AddTransient<SaleDetailViewModel>();
		builder.Services.AddTransient<SaleDetailScreen>();

		// Reportes (consultas JOIN)
		builder.Services.AddSingleton<IReportRepository, ReportRepositoryImpl>();
		builder.Services.AddTransient<ReportsViewModel>();
		builder.Services.AddTransient<ReportsScreen>();

		// Descarga y comparte archivos (PDF)
		builder.Services.AddSingleton<IFileExportService, FileExportService>();
		builder.Services.AddSingleton<IPdfPageRenderer, PdfPageRenderer>();
		builder.Services.AddTransient<PdfPreviewViewModel>();
		builder.Services.AddTransient<PdfPreviewScreen>();
		// Foto de producto con IA de visión
		builder.Services.AddSingleton<IScannerRepository, ScannerRepositoryImpl>();
		builder.Services.AddSingleton<IPhotoService, PhotoService>();
		// Resumen del día con IA
		builder.Services.AddSingleton<ISummaryRepository, SummaryRepositoryImpl>();
		builder.Services.AddTransient<SummaryViewModel>();
		builder.Services.AddTransient<SummaryScreen>();
		// Pantalla "próximamente"
		builder.Services.AddTransient<ComingSoonViewModel>();
		builder.Services.AddTransient<ComingSoonScreen>();
		// Escáner de códigos de barras (cámara)
		builder.Services.AddSingleton<IBarcodeScannerService, BarcodeScannerService>();

		builder.Services.AddSingleton<
	IAppDialogService,
	AppDialogService>();
		return builder.Build();
	}
}
