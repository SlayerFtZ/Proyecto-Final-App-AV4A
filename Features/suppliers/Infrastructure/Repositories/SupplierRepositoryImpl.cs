using AppFinalAv4A.Core.Data;
using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.suppliers.Domain.Entities;
using AppFinalAv4A.Features.suppliers.Domain.Repositories;
using AppFinalAv4A.Features.suppliers.Infrastructure.Models;

namespace AppFinalAv4A.Features.suppliers.Infrastructure.Repositories;

/// <summary>CRUD de /api/proveedores usando la clase genérica CrudApiRepository.</summary>
public sealed class SupplierRepositoryImpl
    : CrudApiRepository<Supplier, SupplierModel, SupplierInput, SupplierRequestModel>, ISupplierRepository
{
    public SupplierRepositoryImpl(IApiClient api) : base(api) { }

    protected override string ResourcePath => "api/proveedores";

    protected override Supplier ToEntity(SupplierModel model)
        => new(model.Id, model.Name, model.Phone, model.Email);

    protected override SupplierRequestModel ToRequest(SupplierInput input) => new()
    {
        Name = input.Name.Trim(),
        Phone = string.IsNullOrWhiteSpace(input.Phone) ? null : input.Phone.Trim(),
        Email = string.IsNullOrWhiteSpace(input.Email) ? null : input.Email.Trim()
    };
}
