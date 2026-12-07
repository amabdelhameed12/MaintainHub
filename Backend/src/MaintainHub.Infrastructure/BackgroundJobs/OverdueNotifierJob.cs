using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Enums;
using MaintainHub.Domain.Repositories;

namespace MaintainHub.Infrastructure.BackgroundJobs;

// Registered as an hourly Hangfire recurring job. Pushes an overdue
// notification to whoever a late work order is assigned to.
public class OverdueNotifierJob
{
    private readonly IWorkOrderRepository _workOrders;
    private readonly IRepository<Notification> _notifications;
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationPublisher _notificationPublisher;

    public OverdueNotifierJob(
        IWorkOrderRepository workOrders,
        IRepository<Notification> notifications,
        IUnitOfWork unitOfWork,
        INotificationPublisher notificationPublisher)
    {
        _workOrders = workOrders;
        _notifications = notifications;
        _unitOfWork = unitOfWork;
        _notificationPublisher = notificationPublisher;
    }

    public async Task RunAsync()
    {
        var overdue = await _workOrders.GetOverdueOpenWorkOrdersAsync();

        foreach (var workOrder in overdue.Where(w => w.AssignedToUserId.HasValue))
        {
            var alreadyNotifiedToday = await _notifications.AnyAsync(n =>
                n.WorkOrderId == workOrder.Id &&
                n.Type == NotificationType.WorkOrderOverdue &&
                n.CreatedAtUtc.Date == DateTime.UtcNow.Date);

            if (alreadyNotifiedToday) continue;

            var notification = new Notification
            {
                UserId = workOrder.AssignedToUserId!.Value,
                Type = NotificationType.WorkOrderOverdue,
                Title = "Work order overdue",
                Body = $"{workOrder.Title} is past its due date.",
                WorkOrderId = workOrder.Id
            };

            _notifications.Add(notification);
            await _notificationPublisher.PublishAsync(notification);
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
