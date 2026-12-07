using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Enums;

namespace MaintainHub.Domain.Repositories;

public record WorkOrderFilterCriteria(
    WorkOrderStatus? Status,
    WorkOrderPriority? Priority,
    int? AssignedToUserId,
    int? AssetId,
    bool? OnlyOverdue,
    int Page,
    int PageSize);

public interface IWorkOrderRepository : IRepository<WorkOrder>
{
    Task<WorkOrder?> GetWithDetailsAsync(int id, CancellationToken ct = default);
    Task<List<WorkOrder>> GetOverdueOpenWorkOrdersAsync(CancellationToken ct = default);
    Task<bool> HasOtherOpenWorkOrdersForAssetAsync(int assetId, int excludeWorkOrderId, CancellationToken ct = default);
    Task<(List<WorkOrder> Items, int TotalCount)> GetFilteredAsync(WorkOrderFilterCriteria criteria, CancellationToken ct = default);
}
