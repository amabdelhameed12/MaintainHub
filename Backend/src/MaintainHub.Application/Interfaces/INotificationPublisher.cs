using MaintainHub.Domain.Entities;

namespace MaintainHub.Application.Interfaces;

// Pushes a notification out over the real-time channel (SignalR). The
// Application layer only knows it can "publish"; Infrastructure/WebAPI wire
// that up to an actual hub.
public interface INotificationPublisher
{
    Task PublishAsync(Notification notification, CancellationToken ct = default);
}
