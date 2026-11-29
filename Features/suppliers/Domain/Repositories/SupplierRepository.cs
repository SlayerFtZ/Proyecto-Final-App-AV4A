using AppFinalAv4A.Core.Data;
using AppFinalAv4A.Features.suppliers.Domain.Entities;

namespace AppFinalAv4A.Features.suppliers.Domain.Repositories;

public interface ISupplierRepository : ICrudRepository<Supplier, SupplierInput>
{
}
