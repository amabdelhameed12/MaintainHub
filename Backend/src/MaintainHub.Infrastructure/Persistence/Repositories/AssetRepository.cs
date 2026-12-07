using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MaintainHub.Infrastructure.Persistence.Repositories;

public class AssetRepository : Repository<Asset>, IAssetRepository
{
    public AssetRepository(AppDbContext context) : base(context)
    {
    }

    public Task<Asset?> GetByQrTokenAsync(Guid qrToken, CancellationToken ct = default) =>
        Set.Include(a => a.Location).ThenInclude(l => l.Site)
           .FirstOrDefaultAsync(a => a.QrToken == qrToken, ct);

    public Task<Asset?> GetWithDetailsAsync(int id, CancellationToken ct = default) =>
        Set.Include(a => a.Location).ThenInclude(l => l.Site)
           .Include(a => a.AssetCategory)
           .FirstOrDefaultAsync(a => a.Id == id, ct);

    public Task<List<Asset>> ListWithDetailsAsync(int? locationId, int? categoryId, CancellationToken ct = default) =>
        Set.Include(a => a.Location).ThenInclude(l => l.Site)
           .Include(a => a.AssetCategory)
           .Where(a => (!locationId.HasValue || a.LocationId == locationId.Value) &&
                       (!categoryId.HasValue || a.AssetCategoryId == categoryId.Value))
           .OrderBy(a => a.Code)
           .ToListAsync(ct);

    public Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken ct = default) =>
        Set.AnyAsync(a => a.Code == code && (!excludeId.HasValue || a.Id != excludeId.Value), ct);
}
