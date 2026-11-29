using AppFinalAv4A.Core.Data;
using AppFinalAv4A.Features.categories.Domain.Entities;

namespace AppFinalAv4A.Features.categories.Domain.Repositories;

public interface ICategoryRepository : ICrudRepository<Category, CategoryInput>
{
}
