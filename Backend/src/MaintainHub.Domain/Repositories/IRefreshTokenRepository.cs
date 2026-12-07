using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;

namespace MaintainHub.Domain.Repositories;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken ct = default);
}
