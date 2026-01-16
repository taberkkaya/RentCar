using GenericRepository;
using RentCarServer.Domain.Abstractions;

namespace RentCarServer.Domain.Branchs;
public interface IBranchRepository : IAuditableRepository<Branch>
{
}
