using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MaintainHub.Infrastructure.Persistence.Repositories;

public class PmScheduleRepository : Repository<PmSchedule>, IPmScheduleRepository
{
    public PmScheduleRepository(AppDbContext context) : base(context)
    {
    }

    public Task<List<PmSchedule>> GetDueSchedulesAsync(DateTime asOfUtc, CancellationToken ct = default) =>
        Set.Include(p => p.Asset)
           .Where(p => p.IsActive && p.NextRunAtUtc <= asOfUtc)
           .ToListAsync(ct);
}
