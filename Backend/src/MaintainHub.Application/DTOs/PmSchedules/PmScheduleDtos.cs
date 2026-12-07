using MaintainHub.Domain.Enums;

namespace MaintainHub.Application.DTOs.PmSchedules;

public record PmScheduleDto(
    int Id,
    string Title,
    string? Instructions,
    PmFrequency Frequency,
    WorkOrderPriority Priority,
    int AssetId,
    string AssetName,
    DateTime NextRunAtUtc,
    DateTime? LastRunAtUtc,
    bool IsActive);

public record CreatePmScheduleRequest(
    string Title,
    string? Instructions,
    PmFrequency Frequency,
    WorkOrderPriority Priority,
    int AssetId,
    DateTime FirstRunAtUtc);

public record UpdatePmScheduleRequest(
    string Title,
    string? Instructions,
    PmFrequency Frequency,
    WorkOrderPriority Priority,
    bool IsActive);
