using MaintainHub.Domain.Enums;

namespace MaintainHub.Domain.Entities;

// Maps a work order's priority to how much time it has before it is overdue.
public static class SlaPolicy
{
    public static TimeSpan ResolveDuration(WorkOrderPriority priority) => priority switch
    {
        WorkOrderPriority.Critical => TimeSpan.FromHours(4),
        WorkOrderPriority.High => TimeSpan.FromHours(24),
        WorkOrderPriority.Medium => TimeSpan.FromDays(3),
        WorkOrderPriority.Low => TimeSpan.FromDays(7),
        _ => TimeSpan.FromDays(7)
    };

    public static DateTime ResolveDueDate(WorkOrderPriority priority, DateTime createdAtUtc)
        => createdAtUtc.Add(ResolveDuration(priority));
}
