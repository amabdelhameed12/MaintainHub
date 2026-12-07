using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.AssetCategories;
using MaintainHub.Application.DTOs.Locations;
using MaintainHub.Application.DTOs.Sites;

namespace MaintainHub.Application.Interfaces;

public interface ISiteService
{
    Task<Result<List<SiteDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<SiteDto>> CreateAsync(CreateSiteRequest request, CancellationToken ct = default);
    Task<Result<SiteDto>> UpdateAsync(int id, UpdateSiteRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}

public interface ILocationService
{
    Task<Result<List<LocationDto>>> GetAllAsync(int? siteId, CancellationToken ct = default);
    Task<Result<LocationDto>> CreateAsync(CreateLocationRequest request, CancellationToken ct = default);
    Task<Result<LocationDto>> UpdateAsync(int id, UpdateLocationRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}

public interface IAssetCategoryService
{
    Task<Result<List<AssetCategoryDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<AssetCategoryDto>> CreateAsync(CreateAssetCategoryRequest request, CancellationToken ct = default);
    Task<Result<AssetCategoryDto>> UpdateAsync(int id, UpdateAssetCategoryRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
