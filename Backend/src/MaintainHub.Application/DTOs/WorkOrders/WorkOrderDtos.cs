using MaintainHub.Application.Common;
using MaintainHub.Domain.Enums;

namespace MaintainHub.Application.DTOs.WorkOrders;

public record WorkOrderListItemDto(
    int Id,
    string Title,
    WorkOrderType Type,
    WorkOrderPriority Priority,
    WorkOrderStatus Status,
    string AssetName,
    string? AssignedToName,
    DateTime DueAtUtc,
    bool IsOverdue,
    DateTime CreatedAtUtc);

public record WorkOrderDetailDto(
    int Id,
    string Title,
    string? Description,
    WorkOrderType Type,
    WorkOrderPriority Priority,
    WorkOrderStatus Status,
    WorkOrderSource Source,
    int AssetId,
    string AssetName,
    int? AssignedToUserId,
    string? AssignedToName,
    string? ReporterName,
    string? ReporterContact,
    DateTime DueAtUtc,
    DateTime? StartedAtUtc,
    DateTime? CompletedAtUtc,
    DateTime? ClosedAtUtc,
    string? ResolutionNotes,
    string? RejectionReason,
    DateTime CreatedAtUtc,
    List<WorkOrderStatusHistoryDto> StatusHistory,
    List<WorkOrderCommentDto> Comments,
    List<WorkOrderAttachmentDto> Attachments);

public record WorkOrderStatusHistoryDto(WorkOrderStatus? FromStatus, WorkOrderStatus ToStatus, DateTime ChangedAtUtc, string? ChangedBy);

public record WorkOrderCommentDto(int Id, string AuthorName, string Body, DateTime CreatedAtUtc);

public record WorkOrderAttachmentDto(int Id, AttachmentKind Kind, string FileName, string Url, DateTime CreatedAtUtc);

public record CreateWorkOrderRequest(
    string Title,
    string? Description,
    WorkOrderType Type,
    WorkOrderPriority Priority,
    int AssetId);

public record CreatePublicWorkOrderRequest(
    Guid AssetQrToken,
    string Description,
    string ReporterName,
    string ReporterContact);

public record AssignWorkOrderRequest(int UserId);

public record CompleteWorkOrderRequest(string? ResolutionNotes);

public record RejectWorkOrderRequest(string Reason);

public record AddWorkOrderCommentRequest(string Body);

public class WorkOrderFilter : PagedQuery
{
    public WorkOrderStatus? Status { get; set; }
    public WorkOrderPriority? Priority { get; set; }
    public int? AssignedToUserId { get; set; }
    public int? AssetId { get; set; }
    public bool? OnlyOverdue { get; set; }
}
