using MaintainHub.Domain.Common;

namespace MaintainHub.Domain.Entities;

public class WorkOrderComment : BaseEntity
{
    public int WorkOrderId { get; set; }
    public WorkOrder WorkOrder { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public string Body { get; set; } = string.Empty;
}
