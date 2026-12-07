using MaintainHub.Domain.Common;
using MaintainHub.Domain.Enums;

namespace MaintainHub.Domain.Entities;

public class WorkOrderStatusHistory : BaseEntity
{
    public int WorkOrderId { get; set; }
    public WorkOrder WorkOrder { get; set; } = null!;

    public WorkOrderStatus? FromStatus { get; set; }
    public WorkOrderStatus ToStatus { get; set; }
    public DateTime ChangedAtUtc { get; set; }
    public string? ChangedBy { get; set; }
}
