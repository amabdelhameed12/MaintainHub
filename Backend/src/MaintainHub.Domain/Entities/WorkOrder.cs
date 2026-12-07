using MaintainHub.Domain.Common;
using MaintainHub.Domain.Enums;

namespace MaintainHub.Domain.Entities;

public class WorkOrder : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public WorkOrderType Type { get; set; }
    public WorkOrderPriority Priority { get; set; }
    public WorkOrderStatus Status { get; private set; } = WorkOrderStatus.New;
    public WorkOrderSource Source { get; set; }

    public int AssetId { get; set; }
    public Asset Asset { get; set; } = null!;

    public int? AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }

    public string? ReporterName { get; set; }
    public string? ReporterContact { get; set; }

    public DateTime DueAtUtc { get; set; }
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public DateTime? ClosedAtUtc { get; set; }
    public string? ResolutionNotes { get; set; }
    public string? RejectionReason { get; set; }

    public int? PmScheduleId { get; set; }
    public PmSchedule? PmSchedule { get; set; }

    [System.ComponentModel.DataAnnotations.Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public ICollection<WorkOrderStatusHistory> StatusHistory { get; set; } = new List<WorkOrderStatusHistory>();
    public ICollection<WorkOrderComment> Comments { get; set; } = new List<WorkOrderComment>();
    public ICollection<WorkOrderAttachment> Attachments { get; set; } = new List<WorkOrderAttachment>();

    public static WorkOrder Create(
        string title,
        string? description,
        WorkOrderType type,
        WorkOrderPriority priority,
        WorkOrderSource source,
        int assetId,
        string? reporterName,
        string? reporterContact,
        DateTime createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Work order title is required.");

        var workOrder = new WorkOrder
        {
            Title = title.Trim(),
            Description = description,
            Type = type,
            Priority = priority,
            Source = source,
            AssetId = assetId,
            ReporterName = reporterName,
            ReporterContact = reporterContact,
            Status = WorkOrderStatus.New,
            DueAtUtc = SlaPolicy.ResolveDueDate(priority, createdAtUtc)
        };

        workOrder.StatusHistory.Add(new WorkOrderStatusHistory
        {
            FromStatus = null,
            ToStatus = WorkOrderStatus.New,
            ChangedAtUtc = createdAtUtc
        });

        return workOrder;
    }

    public void Assign(int userId, string? changedBy)
    {
        if (Status is not (WorkOrderStatus.New or WorkOrderStatus.Assigned))
            throw new DomainException($"Cannot assign a work order in status {Status}.");

        AssignedToUserId = userId;
        TransitionTo(WorkOrderStatus.Assigned, changedBy);
    }

    public void Unassign(string? changedBy)
    {
        if (Status != WorkOrderStatus.Assigned)
            throw new DomainException($"Cannot unassign a work order in status {Status}.");

        AssignedToUserId = null;
        TransitionTo(WorkOrderStatus.New, changedBy);
    }

    public void Start(string? changedBy)
    {
        if (Status is not (WorkOrderStatus.Assigned or WorkOrderStatus.OnHold))
            throw new DomainException($"Cannot start a work order in status {Status}.");

        StartedAtUtc ??= DateTime.UtcNow;
        TransitionTo(WorkOrderStatus.InProgress, changedBy);
    }

    public void Hold(string? changedBy)
    {
        if (Status != WorkOrderStatus.InProgress)
            throw new DomainException($"Cannot hold a work order in status {Status}.");

        TransitionTo(WorkOrderStatus.OnHold, changedBy);
    }

    public void Resume(string? changedBy) => Start(changedBy);

    public void Complete(string? resolutionNotes, string? changedBy)
    {
        if (Status != WorkOrderStatus.InProgress)
            throw new DomainException($"Cannot complete a work order in status {Status}.");

        ResolutionNotes = resolutionNotes;
        CompletedAtUtc = DateTime.UtcNow;
        TransitionTo(WorkOrderStatus.Completed, changedBy);
    }

    public void Close(string? changedBy)
    {
        if (Status != WorkOrderStatus.Completed)
            throw new DomainException($"Cannot close a work order in status {Status}.");

        ClosedAtUtc = DateTime.UtcNow;
        TransitionTo(WorkOrderStatus.Closed, changedBy);
    }

    public void Reject(string reason, string? changedBy)
    {
        if (Status is not (WorkOrderStatus.New or WorkOrderStatus.Assigned))
            throw new DomainException($"Cannot reject a work order in status {Status}.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("A rejection reason is required.");

        RejectionReason = reason;
        TransitionTo(WorkOrderStatus.Rejected, changedBy);
    }

    public void Cancel(string? changedBy)
    {
        if (Status is WorkOrderStatus.Closed or WorkOrderStatus.Rejected or WorkOrderStatus.Cancelled)
            throw new DomainException($"Cannot cancel a work order in status {Status}.");

        TransitionTo(WorkOrderStatus.Cancelled, changedBy);
    }

    public bool IsOverdue(DateTime? atUtc = null)
    {
        var now = atUtc ?? DateTime.UtcNow;
        // Once the technician has finished the job the SLA is met, even if the
        // supervisor has not closed it yet.
        return Status is not (WorkOrderStatus.Completed or WorkOrderStatus.Closed
                   or WorkOrderStatus.Rejected or WorkOrderStatus.Cancelled)
               && now > DueAtUtc;
    }

    private void TransitionTo(WorkOrderStatus newStatus, string? changedBy)
    {
        var previous = Status;
        Status = newStatus;

        StatusHistory.Add(new WorkOrderStatusHistory
        {
            FromStatus = previous,
            ToStatus = newStatus,
            ChangedAtUtc = DateTime.UtcNow,
            ChangedBy = changedBy
        });
    }
}
