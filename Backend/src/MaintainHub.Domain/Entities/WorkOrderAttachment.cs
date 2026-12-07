using MaintainHub.Domain.Common;
using MaintainHub.Domain.Enums;

namespace MaintainHub.Domain.Entities;

public class WorkOrderAttachment : BaseEntity
{
    public int WorkOrderId { get; set; }
    public WorkOrder WorkOrder { get; set; } = null!;

    public AttachmentKind Kind { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string ContentType { get; set; } = string.Empty;
}
