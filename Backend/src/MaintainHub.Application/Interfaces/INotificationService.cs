using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.Notifications;

namespace MaintainHub.Application.Interfaces;

public interface INotificationService
{
    Task<Result<List<NotificationDto>>> GetForUserAsync(int userId, bool onlyUnread, CancellationToken ct = default);
    Task<Result> MarkAsReadAsync(int notificationId, int userId, CancellationToken ct = default);
    Task<Result> MarkAllAsReadAsync(int userId, CancellationToken ct = default);
}
