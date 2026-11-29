using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Core.Presentation;
using AppFinalAv4A.Features.categories.Domain.Entities;
using AppFinalAv4A.Features.categories.Domain.Repositories;
using AppFinalAv4A.Features.categories.Presentation.Screens;
using AppFinalAv4A.Features.Shared.Presentation.Dialogs.Interfaces;

namespace AppFinalAv4A.Features.categories.Presentation.ViewModels;

/// <summary>Lista de categorías (hereda la lista genérica del catálogo).</summary>
public sealed class CategoryListViewModel : CatalogListViewModel<Category, CategoryInput>
{
    public CategoryListViewModel(ICategoryRepository repository, IAppDialogService dialogs, ILocalizationService loc)
        : base(repository, dialogs, loc) { }

    protected override string FormRoute => nameof(CategoryFormScreen);
    public override string EmptyText => T("No categories yet. Tap + to add one.");
    protected override string DefaultErrorMessage => T("Couldn't load categories.");
}

/// <summary>Formulario de categoría (hereda el formulario genérico).</summary>
public sealed class CategoryFormViewModel : CatalogFormViewModel<Category, CategoryInput>
{
    string _name = string.Empty;
    string? _description;

    public CategoryFormViewModel(ICategoryRepository repository, IAppDialogService dialogs, ILocalizationService loc)
        : base(repository, dialogs, loc) { }

    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public string? Description { get => _description; set => SetProperty(ref _description, value); }

    protected override string NewTitle => T("New category");
    protected override string EditTitle => T("Edit category");
    protected override string DeleteName => Name;
    protected override string DefaultErrorMessage => T("Couldn't save the category.");

    protected override void Fill(Category item)
    {
        Name = item.Name;
        Description = item.Description;
    }

    protected override (CategoryInput? Input, string? Error) BuildInput()
        => string.IsNullOrWhiteSpace(Name)
            ? (null, T("Name is required."))
            : (new CategoryInput(Name, Description), null);
}
