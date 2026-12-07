using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Entities;
using Microsoft.AspNetCore.SignalR;

namespace MaintainHub.Infrastructure.Realtime;

public class SignalRNotificationPublisher : INotificationPublisher
{
    private readonly IHubContext<NotificationsHub> _hubContext;

    public SignalRNotificationPublisher(IHubContext<NotificationsHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task PublishAsync(Notification notification, CancellationToken ct = default)
    {
        var payload = new
        {
            notification.Id,
            Type = notification.Type.ToString(),
            notification.Title,
            notification.Body,
            notification.WorkOrderId,
            notification.CreatedAtUtc
        };

        return _hubContext.Clients
            .Group(NotificationsHub.GroupName(notification.UserId.ToString()))
            .SendAsync("notificationReceived", payload, ct);
    }
}
