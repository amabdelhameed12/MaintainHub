using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;

namespace MaintainHub.Domain.Repositories;

public interface IPmScheduleRepository : IRepository<PmSchedule>
{
    Task<List<PmSchedule>> GetDueSchedulesAsync(DateTime asOfUtc, CancellationToken ct = default);
}
