using MaintainHub.Domain.Enums;

namespace MaintainHub.Application.DTOs.Notifications;

public record NotificationDto(
    int Id,
    NotificationType Type,
    string Title,
    string Body,
    int? WorkOrderId,
    bool IsRead,
    DateTime CreatedAtUtc);
