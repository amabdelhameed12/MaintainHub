using MaintainHub.Application.Interfaces;

namespace MaintainHub.Infrastructure.BackgroundJobs;

// Registered as a daily Hangfire recurring job. Looks for PM schedules that
// are due and turns each one into a preventive work order.
public class PmScheduleGeneratorJob
{
    private readonly IPmScheduleService _pmScheduleService;

    public PmScheduleGeneratorJob(IPmScheduleService pmScheduleService)
    {
        _pmScheduleService = pmScheduleService;
    }

    public Task RunAsync() => _pmScheduleService.GenerateDueWorkOrdersAsync();
}
