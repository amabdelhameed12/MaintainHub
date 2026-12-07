using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.Sites;
using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;

namespace MaintainHub.Application.Services;

public class SiteService : ISiteService
{
    private readonly IRepository<Site> _sites;
    private readonly IRepository<Location> _locations;
    private readonly IUnitOfWork _unitOfWork;

    public SiteService(IRepository<Site> sites, IRepository<Location> locations, IUnitOfWork unitOfWork)
    {
        _sites = sites;
        _locations = locations;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<SiteDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var sites = await _sites.GetAllAsync(ct);
        var result = new List<SiteDto>();
        foreach (var site in sites)
        {
            var count = await _locations.CountAsync(l => l.SiteId == site.Id, ct);
            result.Add(new SiteDto(site.Id, site.Name, site.Address, count));
        }

        return Result<List<SiteDto>>.Success(result);
    }

    public async Task<Result<SiteDto>> CreateAsync(CreateSiteRequest request, CancellationToken ct = default)
    {
        var site = new Site { Name = request.Name.Trim(), Address = request.Address };
        _sites.Add(site);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result<SiteDto>.Success(new SiteDto(site.Id, site.Name, site.Address, 0));
    }

    public async Task<Result<SiteDto>> UpdateAsync(int id, UpdateSiteRequest request, CancellationToken ct = default)
    {
        var site = await _sites.GetByIdAsync(id, ct);
        if (site is null)
            return Result<SiteDto>.Failure("Site not found.");

        site.Name = request.Name.Trim();
        site.Address = request.Address;
        _sites.Update(site);
        await _unitOfWork.SaveChangesAsync(ct);

        var count = await _locations.CountAsync(l => l.SiteId == id, ct);
        return Result<SiteDto>.Success(new SiteDto(site.Id, site.Name, site.Address, count));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var site = await _sites.GetByIdAsync(id, ct);
        if (site is null)
            return Result.Failure("Site not found.");

        if (await _locations.AnyAsync(l => l.SiteId == id, ct))
            return Result.Failure("Cannot delete a site that still has locations.");

        _sites.Remove(site);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
