using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.Locations;
using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;

namespace MaintainHub.Application.Services;

public class LocationService : ILocationService
{
    private readonly IRepository<Location> _locations;
    private readonly IRepository<Site> _sites;
    private readonly IRepository<Asset> _assets;
    private readonly IUnitOfWork _unitOfWork;

    public LocationService(
        IRepository<Location> locations,
        IRepository<Site> sites,
        IRepository<Asset> assets,
        IUnitOfWork unitOfWork)
    {
        _locations = locations;
        _sites = sites;
        _assets = assets;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<LocationDto>>> GetAllAsync(int? siteId, CancellationToken ct = default)
    {
        var locations = siteId.HasValue
            ? await _locations.FindAsync(l => l.SiteId == siteId.Value, ct)
            : await _locations.GetAllAsync(ct);

        var result = new List<LocationDto>();
        foreach (var location in locations)
        {
            var site = await _sites.GetByIdAsync(location.SiteId, ct);
            var assetCount = await _assets.CountAsync(a => a.LocationId == location.Id, ct);
            result.Add(new LocationDto(location.Id, location.Name, location.Floor, location.SiteId, site?.Name ?? "", assetCount));
        }

        return Result<List<LocationDto>>.Success(result);
    }

    public async Task<Result<LocationDto>> CreateAsync(CreateLocationRequest request, CancellationToken ct = default)
    {
        var site = await _sites.GetByIdAsync(request.SiteId, ct);
        if (site is null)
            return Result<LocationDto>.Failure("Site not found.");

        var location = new Location { Name = request.Name.Trim(), Floor = request.Floor, SiteId = request.SiteId };
        _locations.Add(location);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<LocationDto>.Success(new LocationDto(location.Id, location.Name, location.Floor, site.Id, site.Name, 0));
    }

    public async Task<Result<LocationDto>> UpdateAsync(int id, UpdateLocationRequest request, CancellationToken ct = default)
    {
        var location = await _locations.GetByIdAsync(id, ct);
        if (location is null)
            return Result<LocationDto>.Failure("Location not found.");

        var site = await _sites.GetByIdAsync(request.SiteId, ct);
        if (site is null)
            return Result<LocationDto>.Failure("Site not found.");

        location.Name = request.Name.Trim();
        location.Floor = request.Floor;
        location.SiteId = request.SiteId;
        _locations.Update(location);
        await _unitOfWork.SaveChangesAsync(ct);

        var assetCount = await _assets.CountAsync(a => a.LocationId == id, ct);
        return Result<LocationDto>.Success(new LocationDto(location.Id, location.Name, location.Floor, site.Id, site.Name, assetCount));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var location = await _locations.GetByIdAsync(id, ct);
        if (location is null)
            return Result.Failure("Location not found.");

        if (await _assets.AnyAsync(a => a.LocationId == id, ct))
            return Result.Failure("Cannot delete a location that still has assets.");

        _locations.Remove(location);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
