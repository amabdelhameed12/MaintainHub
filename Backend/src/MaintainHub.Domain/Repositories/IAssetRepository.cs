using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;

namespace MaintainHub.Domain.Repositories;

public interface IAssetRepository : IRepository<Asset>
{
    Task<Asset?> GetByQrTokenAsync(Guid qrToken, CancellationToken ct = default);
    Task<Asset?> GetWithDetailsAsync(int id, CancellationToken ct = default);
    Task<List<Asset>> ListWithDetailsAsync(int? locationId, int? categoryId, CancellationToken ct = default);
    Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken ct = default);
}
