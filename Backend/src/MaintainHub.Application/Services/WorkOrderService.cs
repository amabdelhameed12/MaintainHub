using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.WorkOrders;
using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Enums;
using MaintainHub.Domain.Repositories;

namespace MaintainHub.Application.Services;

public class WorkOrderService : IWorkOrderService
{
    private readonly IWorkOrderRepository _workOrders;
    private readonly IAssetRepository _assets;
    private readonly IRepository<User> _users;
    private readonly IRepository<Notification> _notifications;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileStorage _fileStorage;
    private readonly INotificationPublisher _notificationPublisher;

    public WorkOrderService(
        IWorkOrderRepository workOrders,
        IAssetRepository assets,
        IRepository<User> users,
        IRepository<Notification> notifications,
        IUnitOfWork unitOfWork,
        IFileStorage fileStorage,
        INotificationPublisher notificationPublisher)
    {
        _workOrders = workOrders;
        _assets = assets;
        _users = users;
        _notifications = notifications;
        _unitOfWork = unitOfWork;
        _fileStorage = fileStorage;
        _notificationPublisher = notificationPublisher;
    }

    public async Task<Result<PagedResult<WorkOrderListItemDto>>> GetFilteredAsync(WorkOrderFilter filter, CancellationToken ct = default)
    {
        var criteria = new WorkOrderFilterCriteria(
            filter.Status, filter.Priority, filter.AssignedToUserId, filter.AssetId, filter.OnlyOverdue,
            filter.Page, filter.PageSize);

        var (items, totalCount) = await _workOrders.GetFilteredAsync(criteria, ct);

        var dtos = items.Select(w => new WorkOrderListItemDto(
            w.Id, w.Title, w.Type, w.Priority, w.Status,
            w.Asset.Name, w.AssignedToUser?.FullName, w.DueAtUtc, w.IsOverdue(), w.CreatedAtUtc)).ToList();

        return Result<PagedResult<WorkOrderListItemDto>>.Success(new PagedResult<WorkOrderListItemDto>
        {
            Items = dtos,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        });
    }

    public async Task<Result<WorkOrderDetailDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var workOrder = await _workOrders.GetWithDetailsAsync(id, ct);
        if (workOrder is null)
            return Result<WorkOrderDetailDto>.Failure("Work order not found.");

        return Result<WorkOrderDetailDto>.Success(MapDetail(workOrder));
    }

    public async Task<Result<WorkOrderDetailDto>> CreateAsync(CreateWorkOrderRequest request, int createdByUserId, CancellationToken ct = default)
    {
        var asset = await _assets.GetByIdAsync(request.AssetId, ct);
        if (asset is null)
            return Result<WorkOrderDetailDto>.Failure("Asset not found.");

        var workOrder = WorkOrder.Create(
            request.Title, request.Description, request.Type, request.Priority,
            WorkOrderSource.InternalApp, request.AssetId, null, null, DateTime.UtcNow);

        _workOrders.Add(workOrder);
        await _unitOfWork.SaveChangesAsync(ct);

        var full = await _workOrders.GetWithDetailsAsync(workOrder.Id, ct);
        return Result<WorkOrderDetailDto>.Success(MapDetail(full!));
    }

    public async Task<Result<WorkOrderDetailDto>> CreateFromPublicReportAsync(CreatePublicWorkOrderRequest request, CancellationToken ct = default)
    {
        var asset = await _assets.GetByQrTokenAsync(request.AssetQrToken, ct);
        if (asset is null)
            return Result<WorkOrderDetailDto>.Failure("Asset not found.");

        var title = $"Issue reported: {asset.Name}";
        var workOrder = WorkOrder.Create(
            title, request.Description, WorkOrderType.Corrective, WorkOrderPriority.Medium,
            WorkOrderSource.PublicQrReport, asset.Id, request.ReporterName, request.ReporterContact, DateTime.UtcNow);

        _workOrders.Add(workOrder);
        await _unitOfWork.SaveChangesAsync(ct);

        var full = await _workOrders.GetWithDetailsAsync(workOrder.Id, ct);
        return Result<WorkOrderDetailDto>.Success(MapDetail(full!));
    }

    public async Task<Result<WorkOrderDetailDto>> AssignAsync(int id, AssignWorkOrderRequest request, string? changedBy, CancellationToken ct = default)
    {
        var workOrder = await _workOrders.GetWithDetailsAsync(id, ct);
        if (workOrder is null)
            return Result<WorkOrderDetailDto>.Failure("Work order not found.");

        var user = await _users.GetByIdAsync(request.UserId, ct);
        if (user is null)
            return Result<WorkOrderDetailDto>.Failure("User not found.");

        try
        {
            workOrder.Assign(request.UserId, changedBy);
        }
        catch (DomainException ex)
        {
            return Result<WorkOrderDetailDto>.Failure(ex.Message);
        }

        await NotifyAsync(user.Id, NotificationType.WorkOrderAssigned,
            "New work order assigned", $"You were assigned: {workOrder.Title}", workOrder.Id, ct);

        await _unitOfWork.SaveChangesAsync(ct);

        var full = await _workOrders.GetWithDetailsAsync(id, ct);
        return Result<WorkOrderDetailDto>.Success(MapDetail(full!));
    }

    public async Task<Result<WorkOrderDetailDto>> StartAsync(int id, string? changedBy, CancellationToken ct = default)
        => await ChangeStatusAsync(id, changedBy, ct, workOrder =>
        {
            workOrder.Start(changedBy);
            workOrder.Asset.MarkUnderMaintenance();
        });

    public async Task<Result<WorkOrderDetailDto>> HoldAsync(int id, string? changedBy, CancellationToken ct = default)
        => await ChangeStatusAsync(id, changedBy, ct, workOrder => workOrder.Hold(changedBy));

    public async Task<Result<WorkOrderDetailDto>> CompleteAsync(int id, CompleteWorkOrderRequest request, string? changedBy, CancellationToken ct = default)
        => await ChangeStatusAsync(id, changedBy, ct, workOrder => workOrder.Complete(request.ResolutionNotes, changedBy));

    public async Task<Result<WorkOrderDetailDto>> CloseAsync(int id, string? changedBy, CancellationToken ct = default)
        => await ChangeStatusAsyncWithAssetSync(id, changedBy, ct, async workOrder =>
        {
            workOrder.Close(changedBy);
            var stillBusy = await _workOrders.HasOtherOpenWorkOrdersForAssetAsync(workOrder.AssetId, workOrder.Id, ct);
            if (!stillBusy)
                workOrder.Asset.MarkOperational();
        });

    public async Task<Result<WorkOrderDetailDto>> RejectAsync(int id, RejectWorkOrderRequest request, string? changedBy, CancellationToken ct = default)
        => await ChangeStatusAsync(id, changedBy, ct, workOrder => workOrder.Reject(request.Reason, changedBy));

    public async Task<Result<WorkOrderDetailDto>> CancelAsync(int id, string? changedBy, CancellationToken ct = default)
        => await ChangeStatusAsyncWithAssetSync(id, changedBy, ct, async workOrder =>
        {
            workOrder.Cancel(changedBy);
            var stillBusy = await _workOrders.HasOtherOpenWorkOrdersForAssetAsync(workOrder.AssetId, workOrder.Id, ct);
            if (!stillBusy)
                workOrder.Asset.MarkOperational();
        });

    public async Task<Result<WorkOrderCommentDto>> AddCommentAsync(int id, AddWorkOrderCommentRequest request, int userId, CancellationToken ct = default)
    {
        var workOrder = await _workOrders.GetByIdAsync(id, ct);
        if (workOrder is null)
            return Result<WorkOrderCommentDto>.Failure("Work order not found.");

        var user = await _users.GetByIdAsync(userId, ct);
        if (user is null)
            return Result<WorkOrderCommentDto>.Failure("User not found.");

        var comment = new WorkOrderComment { WorkOrderId = id, UserId = userId, Body = request.Body.Trim() };
        workOrder.Comments.Add(comment);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<WorkOrderCommentDto>.Success(new WorkOrderCommentDto(comment.Id, user.FullName, comment.Body, comment.CreatedAtUtc));
    }

    public async Task<Result<WorkOrderAttachmentDto>> AddAttachmentAsync(int id, Stream content, string fileName, string contentType, AttachmentKind kind, CancellationToken ct = default)
    {
        var workOrder = await _workOrders.GetByIdAsync(id, ct);
        if (workOrder is null)
            return Result<WorkOrderAttachmentDto>.Failure("Work order not found.");

        var stored = await _fileStorage.SaveAsync(content, fileName, contentType, $"work-orders/{id}", ct);

        var attachment = new WorkOrderAttachment
        {
            WorkOrderId = id,
            Kind = kind,
            FileName = stored.FileName,
            StoragePath = stored.StoragePath,
            SizeBytes = stored.SizeBytes,
            ContentType = contentType
        };

        workOrder.Attachments.Add(attachment);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<WorkOrderAttachmentDto>.Success(new WorkOrderAttachmentDto(
            attachment.Id, attachment.Kind, attachment.FileName, _fileStorage.GetPublicUrl(attachment.StoragePath), attachment.CreatedAtUtc));
    }

    private async Task<Result<WorkOrderDetailDto>> ChangeStatusAsync(
        int id, string? changedBy, CancellationToken ct, Action<WorkOrder> mutate)
    {
        var workOrder = await _workOrders.GetWithDetailsAsync(id, ct);
        if (workOrder is null)
            return Result<WorkOrderDetailDto>.Failure("Work order not found.");

        try
        {
            mutate(workOrder);
        }
        catch (DomainException ex)
        {
            return Result<WorkOrderDetailDto>.Failure(ex.Message);
        }

        if (workOrder.AssignedToUserId.HasValue)
        {
            await NotifyAsync(workOrder.AssignedToUserId.Value, NotificationType.WorkOrderStatusChanged,
                "Work order status changed", $"{workOrder.Title} is now {workOrder.Status}", workOrder.Id, ct);
        }

        await _unitOfWork.SaveChangesAsync(ct);

        var full = await _workOrders.GetWithDetailsAsync(id, ct);
        return Result<WorkOrderDetailDto>.Success(MapDetail(full!));
    }

    private async Task<Result<WorkOrderDetailDto>> ChangeStatusAsyncWithAssetSync(
        int id, string? changedBy, CancellationToken ct, Func<WorkOrder, Task> mutate)
    {
        var workOrder = await _workOrders.GetWithDetailsAsync(id, ct);
        if (workOrder is null)
            return Result<WorkOrderDetailDto>.Failure("Work order not found.");

        try
        {
            await mutate(workOrder);
        }
        catch (DomainException ex)
        {
            return Result<WorkOrderDetailDto>.Failure(ex.Message);
        }

        if (workOrder.AssignedToUserId.HasValue)
        {
            await NotifyAsync(workOrder.AssignedToUserId.Value, NotificationType.WorkOrderStatusChanged,
                "Work order status changed", $"{workOrder.Title} is now {workOrder.Status}", workOrder.Id, ct);
        }

        await _unitOfWork.SaveChangesAsync(ct);

        var full = await _workOrders.GetWithDetailsAsync(id, ct);
        return Result<WorkOrderDetailDto>.Success(MapDetail(full!));
    }

    private async Task NotifyAsync(int userId, NotificationType type, string title, string body, int workOrderId, CancellationToken ct)
    {
        var notification = new Notification
        {
            UserId = userId,
            Type = type,
            Title = title,
            Body = body,
            WorkOrderId = workOrderId
        };

        _notifications.Add(notification);
        await _notificationPublisher.PublishAsync(notification, ct);
    }

    private WorkOrderDetailDto MapDetail(WorkOrder w) => new(
        w.Id, w.Title, w.Description, w.Type, w.Priority, w.Status, w.Source,
        w.AssetId, w.Asset.Name, w.AssignedToUserId, w.AssignedToUser?.FullName,
        w.ReporterName, w.ReporterContact, w.DueAtUtc, w.StartedAtUtc, w.CompletedAtUtc, w.ClosedAtUtc,
        w.ResolutionNotes, w.RejectionReason, w.CreatedAtUtc,
        w.StatusHistory.OrderBy(h => h.ChangedAtUtc)
            .Select(h => new WorkOrderStatusHistoryDto(h.FromStatus, h.ToStatus, h.ChangedAtUtc, h.ChangedBy)).ToList(),
        w.Comments.OrderBy(c => c.CreatedAtUtc)
            .Select(c => new WorkOrderCommentDto(c.Id, c.User.FullName, c.Body, c.CreatedAtUtc)).ToList(),
        w.Attachments.OrderBy(a => a.CreatedAtUtc)
            .Select(a => new WorkOrderAttachmentDto(a.Id, a.Kind, a.FileName, _fileStorage.GetPublicUrl(a.StoragePath), a.CreatedAtUtc)).ToList());
}
