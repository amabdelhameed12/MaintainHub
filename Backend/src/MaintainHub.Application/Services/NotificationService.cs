using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.Notifications;
using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;

namespace MaintainHub.Application.Services;

public class NotificationService : INotificationService
{
    private readonly IRepository<Notification> _notifications;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationService(IRepository<Notification> notifications, IUnitOfWork unitOfWork)
    {
        _notifications = notifications;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<NotificationDto>>> GetForUserAsync(int userId, bool onlyUnread, CancellationToken ct = default)
    {
        var notifications = await _notifications.FindAsync(
            n => n.UserId == userId && (!onlyUnread || !n.IsRead), ct);

        var dtos = notifications
            .OrderByDescending(n => n.CreatedAtUtc)
            .Select(n => new NotificationDto(n.Id, n.Type, n.Title, n.Body, n.WorkOrderId, n.IsRead, n.CreatedAtUtc))
            .ToList();

        return Result<List<NotificationDto>>.Success(dtos);
    }

    public async Task<Result> MarkAsReadAsync(int notificationId, int userId, CancellationToken ct = default)
    {
        var notification = await _notifications.GetByIdAsync(notificationId, ct);
        if (notification is null || notification.UserId != userId)
            return Result.Failure("Notification not found.");

        notification.MarkRead();
        _notifications.Update(notification);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> MarkAllAsReadAsync(int userId, CancellationToken ct = default)
    {
        var notifications = await _notifications.FindAsync(n => n.UserId == userId && !n.IsRead, ct);
        foreach (var notification in notifications)
        {
            notification.MarkRead();
            _notifications.Update(notification);
        }

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
