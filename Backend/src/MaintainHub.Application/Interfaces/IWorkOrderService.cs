using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.WorkOrders;

namespace MaintainHub.Application.Interfaces;

public interface IWorkOrderService
{
    Task<Result<PagedResult<WorkOrderListItemDto>>> GetFilteredAsync(WorkOrderFilter filter, CancellationToken ct = default);
    Task<Result<WorkOrderDetailDto>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<WorkOrderDetailDto>> CreateAsync(CreateWorkOrderRequest request, int createdByUserId, CancellationToken ct = default);
    Task<Result<WorkOrderDetailDto>> CreateFromPublicReportAsync(CreatePublicWorkOrderRequest request, CancellationToken ct = default);
    Task<Result<WorkOrderDetailDto>> AssignAsync(int id, AssignWorkOrderRequest request, string? changedBy, CancellationToken ct = default);
    Task<Result<WorkOrderDetailDto>> StartAsync(int id, string? changedBy, CancellationToken ct = default);
    Task<Result<WorkOrderDetailDto>> HoldAsync(int id, string? changedBy, CancellationToken ct = default);
    Task<Result<WorkOrderDetailDto>> CompleteAsync(int id, CompleteWorkOrderRequest request, string? changedBy, CancellationToken ct = default);
    Task<Result<WorkOrderDetailDto>> CloseAsync(int id, string? changedBy, CancellationToken ct = default);
    Task<Result<WorkOrderDetailDto>> RejectAsync(int id, RejectWorkOrderRequest request, string? changedBy, CancellationToken ct = default);
    Task<Result<WorkOrderDetailDto>> CancelAsync(int id, string? changedBy, CancellationToken ct = default);
    Task<Result<WorkOrderCommentDto>> AddCommentAsync(int id, AddWorkOrderCommentRequest request, int userId, CancellationToken ct = default);
    Task<Result<WorkOrderAttachmentDto>> AddAttachmentAsync(int id, Stream content, string fileName, string contentType, MaintainHub.Domain.Enums.AttachmentKind kind, CancellationToken ct = default);
}
