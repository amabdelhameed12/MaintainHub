using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Enums;
using MaintainHub.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MaintainHub.Infrastructure.Persistence.Repositories;

public class WorkOrderRepository : Repository<WorkOrder>, IWorkOrderRepository
{
    private static readonly WorkOrderStatus[] ClosedStatuses =
    {
        WorkOrderStatus.Closed, WorkOrderStatus.Rejected, WorkOrderStatus.Cancelled
    };

    public WorkOrderRepository(AppDbContext context) : base(context)
    {
    }

    private IQueryable<WorkOrder> WithDetails() => Set
        .Include(w => w.Asset)
        .Include(w => w.AssignedToUser)
        .Include(w => w.StatusHistory)
        .Include(w => w.Comments).ThenInclude(c => c.User)
        .Include(w => w.Attachments);

    public Task<WorkOrder?> GetWithDetailsAsync(int id, CancellationToken ct = default) =>
        WithDetails().FirstOrDefaultAsync(w => w.Id == id, ct);

    public Task<List<WorkOrder>> GetOverdueOpenWorkOrdersAsync(CancellationToken ct = default) =>
        Set.Include(w => w.AssignedToUser)
           .Where(w => !ClosedStatuses.Contains(w.Status) && w.DueAtUtc < DateTime.UtcNow)
           .ToListAsync(ct);

    public Task<bool> HasOtherOpenWorkOrdersForAssetAsync(int assetId, int excludeWorkOrderId, CancellationToken ct = default) =>
        Set.AnyAsync(w => w.AssetId == assetId && w.Id != excludeWorkOrderId && !ClosedStatuses.Contains(w.Status), ct);

    public async Task<(List<WorkOrder> Items, int TotalCount)> GetFilteredAsync(
        WorkOrderFilterCriteria criteria, CancellationToken ct = default)
    {
        var query = Set.Include(w => w.Asset).Include(w => w.AssignedToUser).AsQueryable();

        if (criteria.Status.HasValue) query = query.Where(w => w.Status == criteria.Status.Value);
        if (criteria.Priority.HasValue) query = query.Where(w => w.Priority == criteria.Priority.Value);
        if (criteria.AssignedToUserId.HasValue) query = query.Where(w => w.AssignedToUserId == criteria.AssignedToUserId.Value);
        if (criteria.AssetId.HasValue) query = query.Where(w => w.AssetId == criteria.AssetId.Value);
        if (criteria.OnlyOverdue == true)
            query = query.Where(w => !ClosedStatuses.Contains(w.Status) && w.DueAtUtc < DateTime.UtcNow);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(w => w.CreatedAtUtc)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }
}
