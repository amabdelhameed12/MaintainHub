using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.PmSchedules;
using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Enums;
using MaintainHub.Domain.Repositories;

namespace MaintainHub.Application.Services;

public class PmScheduleService : IPmScheduleService
{
    private readonly IPmScheduleRepository _schedules;
    private readonly IAssetRepository _assets;
    private readonly IWorkOrderRepository _workOrders;
    private readonly IUnitOfWork _unitOfWork;

    public PmScheduleService(
        IPmScheduleRepository schedules,
        IAssetRepository assets,
        IWorkOrderRepository workOrders,
        IUnitOfWork unitOfWork)
    {
        _schedules = schedules;
        _assets = assets;
        _workOrders = workOrders;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<PmScheduleDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var schedules = await _schedules.GetAllAsync(ct);
        var result = new List<PmScheduleDto>();
        foreach (var schedule in schedules)
        {
            var asset = await _assets.GetByIdAsync(schedule.AssetId, ct);
            result.Add(ToDto(schedule, asset?.Name ?? ""));
        }

        return Result<List<PmScheduleDto>>.Success(result);
    }

    public async Task<Result<PmScheduleDto>> CreateAsync(CreatePmScheduleRequest request, CancellationToken ct = default)
    {
        var asset = await _assets.GetByIdAsync(request.AssetId, ct);
        if (asset is null)
            return Result<PmScheduleDto>.Failure("Asset not found.");

        var schedule = new PmSchedule
        {
            Title = request.Title.Trim(),
            Instructions = request.Instructions,
            Frequency = request.Frequency,
            Priority = request.Priority,
            AssetId = request.AssetId,
            NextRunAtUtc = request.FirstRunAtUtc
        };

        _schedules.Add(schedule);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<PmScheduleDto>.Success(ToDto(schedule, asset.Name));
    }

    public async Task<Result<PmScheduleDto>> UpdateAsync(int id, UpdatePmScheduleRequest request, CancellationToken ct = default)
    {
        var schedule = await _schedules.GetByIdAsync(id, ct);
        if (schedule is null)
            return Result<PmScheduleDto>.Failure("PM schedule not found.");

        schedule.Title = request.Title.Trim();
        schedule.Instructions = request.Instructions;
        schedule.Frequency = request.Frequency;
        schedule.Priority = request.Priority;
        if (!request.IsActive) schedule.Deactivate(); else schedule.IsActive = true;

        _schedules.Update(schedule);
        await _unitOfWork.SaveChangesAsync(ct);

        var asset = await _assets.GetByIdAsync(schedule.AssetId, ct);
        return Result<PmScheduleDto>.Success(ToDto(schedule, asset?.Name ?? ""));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var schedule = await _schedules.GetByIdAsync(id, ct);
        if (schedule is null)
            return Result.Failure("PM schedule not found.");

        _schedules.Remove(schedule);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<int> GenerateDueWorkOrdersAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var dueSchedules = await _schedules.GetDueSchedulesAsync(now, ct);
        var generated = 0;

        foreach (var schedule in dueSchedules)
        {
            var workOrder = WorkOrder.Create(
                schedule.Title,
                schedule.Instructions,
                WorkOrderType.Preventive,
                schedule.Priority,
                WorkOrderSource.PreventiveSchedule,
                schedule.AssetId,
                null,
                null,
                now);

            workOrder.PmScheduleId = schedule.Id;
            _workOrders.Add(workOrder);

            schedule.AdvanceToNextRun(now);
            _schedules.Update(schedule);

            generated++;
        }

        if (generated > 0)
            await _unitOfWork.SaveChangesAsync(ct);

        return generated;
    }

    private static PmScheduleDto ToDto(PmSchedule schedule, string assetName) => new(
        schedule.Id, schedule.Title, schedule.Instructions, schedule.Frequency, schedule.Priority,
        schedule.AssetId, assetName, schedule.NextRunAtUtc, schedule.LastRunAtUtc, schedule.IsActive);
}
