using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.Dashboard;
using MaintainHub.Application.DTOs.PmSchedules;

namespace MaintainHub.Application.Interfaces;

public interface IPmScheduleService
{
    Task<Result<List<PmScheduleDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<PmScheduleDto>> CreateAsync(CreatePmScheduleRequest request, CancellationToken ct = default);
    Task<Result<PmScheduleDto>> UpdateAsync(int id, UpdatePmScheduleRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);

    // Called by the Hangfire recurring job: finds schedules due to run and
    // generates a preventive work order for each.
    Task<int> GenerateDueWorkOrdersAsync(CancellationToken ct = default);
}

public interface IDashboardService
{
    Task<Result<DashboardSummaryDto>> GetSummaryAsync(CancellationToken ct = default);
}
