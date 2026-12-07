using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;

namespace MaintainHub.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetWithRoleAsync(int id, CancellationToken ct = default);
}
