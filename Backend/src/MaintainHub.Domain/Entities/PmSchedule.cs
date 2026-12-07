using MaintainHub.Domain.Common;
using MaintainHub.Domain.Enums;

namespace MaintainHub.Domain.Entities;

public class PmSchedule : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public PmFrequency Frequency { get; set; }
    public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;

    public int AssetId { get; set; }
    public Asset Asset { get; set; } = null!;

    public DateTime NextRunAtUtc { get; set; }
    public DateTime? LastRunAtUtc { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<WorkOrder> GeneratedWorkOrders { get; set; } = new List<WorkOrder>();

    public void AdvanceToNextRun(DateTime fromUtc)
    {
        LastRunAtUtc = fromUtc;
        NextRunAtUtc = Frequency switch
        {
            PmFrequency.Daily => fromUtc.AddDays(1),
            PmFrequency.Weekly => fromUtc.AddDays(7),
            PmFrequency.Monthly => fromUtc.AddMonths(1),
            PmFrequency.Quarterly => fromUtc.AddMonths(3),
            PmFrequency.Yearly => fromUtc.AddYears(1),
            _ => fromUtc.AddMonths(1)
        };
    }

    public void Deactivate() => IsActive = false;
}
