using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.Dashboard;
using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Enums;
using MaintainHub.Domain.Repositories;

namespace MaintainHub.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IWorkOrderRepository _workOrders;
    private readonly IRepository<Asset> _assets;

    public DashboardService(IWorkOrderRepository workOrders, IRepository<Asset> assets)
    {
        _workOrders = workOrders;
        _assets = assets;
    }

    public async Task<Result<DashboardSummaryDto>> GetSummaryAsync(CancellationToken ct = default)
    {
        var closedStatuses = new[] { WorkOrderStatus.Closed, WorkOrderStatus.Rejected, WorkOrderStatus.Cancelled };

        var workOrders = await _workOrders.FindAsync(w => !w.IsDeleted, ct);
        var assets = await _assets.FindAsync(a => !a.IsDeleted, ct);

        var openWorkOrders = workOrders.Where(w => !closedStatuses.Contains(w.Status)).ToList();
        var overdue = openWorkOrders.Count(w => w.IsOverdue());

        var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var completedThisMonth = workOrders.Count(w =>
            w.Status is WorkOrderStatus.Completed or WorkOrderStatus.Closed &&
            w.CompletedAtUtc >= startOfMonth);

        var byStatus = workOrders
            .GroupBy(w => w.Status)
            .Select(g => new StatusCountDto(g.Key.ToString(), g.Count()))
            .OrderBy(s => s.Status)
            .ToList();

        var byPriority = openWorkOrders
            .GroupBy(w => w.Priority)
            .Select(g => new PriorityCountDto(g.Key.ToString(), g.Count()))
            .OrderBy(p => p.Priority)
            .ToList();

        var sixMonthsAgo = DateTime.UtcNow.AddMonths(-5);
        var trend = Enumerable.Range(0, 6)
            .Select(offset => sixMonthsAgo.AddMonths(offset))
            .Select(month => new MonthlyTrendDto(
                month.ToString("yyyy-MM"),
                workOrders.Count(w =>
                    w.CompletedAtUtc.HasValue &&
                    w.CompletedAtUtc.Value.Year == month.Year &&
                    w.CompletedAtUtc.Value.Month == month.Month)))
            .ToList();

        return Result<DashboardSummaryDto>.Success(new DashboardSummaryDto(
            OpenWorkOrders: openWorkOrders.Count,
            OverdueWorkOrders: overdue,
            CompletedThisMonth: completedThisMonth,
            OperationalAssets: assets.Count(a => a.Status == AssetStatus.Operational),
            UnderMaintenanceAssets: assets.Count(a => a.Status == AssetStatus.UnderMaintenance),
            OutOfServiceAssets: assets.Count(a => a.Status == AssetStatus.OutOfService),
            ByStatus: byStatus,
            ByPriority: byPriority,
            CompletedByMonth: trend));
    }
}
