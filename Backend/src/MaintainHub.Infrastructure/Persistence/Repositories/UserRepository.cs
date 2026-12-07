using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MaintainHub.Infrastructure.Persistence.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        Set.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<User?> GetWithRoleAsync(int id, CancellationToken ct = default) =>
        Set.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id, ct);
}
