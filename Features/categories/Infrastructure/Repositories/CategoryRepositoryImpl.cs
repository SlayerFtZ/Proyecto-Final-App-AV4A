using AppFinalAv4A.Core.Data;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.categories.Domain.Entities;
using AppFinalAv4A.Features.categories.Domain.Repositories;
using AppFinalAv4A.Features.categories.Infrastructure.Models;

namespace AppFinalAv4A.Features.categories.Infrastructure.Repositories;

/// <summary>CRUD de /api/categorias usando la clase genérica CrudApiRepository.</summary>
public sealed class CategoryRepositoryImpl
    : CrudApiRepository<Category, CategoryModel, CategoryInput, CategoryRequestModel>, ICategoryRepository
{
    public CategoryRepositoryImpl(IApiClient api) : base(api) { }

    protected override string ResourcePath => "api/categorias";

    protected override Category ToEntity(CategoryModel model)
        => new(model.Id, model.Name, model.Description);

    protected override CategoryRequestModel ToRequest(CategoryInput input) => new()
    {
        Name = input.Name.Trim(),
        Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim()
    };
}
