using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.Assets;
using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Repositories;

namespace MaintainHub.Application.Services;

public class AssetService : IAssetService
{
    private readonly IAssetRepository _assets;
    private readonly IRepository<Location> _locations;
    private readonly IRepository<AssetCategory> _categories;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IQrCodeService _qrCodeService;
    private readonly IPublicUrlProvider _publicUrlProvider;

    public AssetService(
        IAssetRepository assets,
        IRepository<Location> locations,
        IRepository<AssetCategory> categories,
        IUnitOfWork unitOfWork,
        IQrCodeService qrCodeService,
        IPublicUrlProvider publicUrlProvider)
    {
        _assets = assets;
        _locations = locations;
        _categories = categories;
        _unitOfWork = unitOfWork;
        _qrCodeService = qrCodeService;
        _publicUrlProvider = publicUrlProvider;
    }

    public async Task<Result<List<AssetDto>>> GetAllAsync(int? locationId, int? categoryId, CancellationToken ct = default)
    {
        var assets = await _assets.FindAsync(a =>
            (!locationId.HasValue || a.LocationId == locationId.Value) &&
            (!categoryId.HasValue || a.AssetCategoryId == categoryId.Value), ct);

        var result = new List<AssetDto>();
        foreach (var asset in assets)
        {
            var dto = await ToDtoAsync(asset, ct);
            if (dto is not null) result.Add(dto);
        }

        return Result<List<AssetDto>>.Success(result);
    }

    public async Task<Result<AssetDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var asset = await _assets.GetWithDetailsAsync(id, ct);
        if (asset is null)
            return Result<AssetDto>.Failure("Asset not found.");

        return Result<AssetDto>.Success(MapWithIncludedRefs(asset));
    }

    public async Task<Result<AssetDto>> CreateAsync(CreateAssetRequest request, CancellationToken ct = default)
    {
        if (await _assets.CodeExistsAsync(request.Code, null, ct))
            return Result<AssetDto>.Failure("An asset with this code already exists.");

        var location = await _locations.GetByIdAsync(request.LocationId, ct);
        if (location is null)
            return Result<AssetDto>.Failure("Location not found.");

        var category = await _categories.GetByIdAsync(request.AssetCategoryId, ct);
        if (category is null)
            return Result<AssetDto>.Failure("Asset category not found.");

        var asset = new Asset
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim(),
            Manufacturer = request.Manufacturer,
            ModelNumber = request.ModelNumber,
            SerialNumber = request.SerialNumber,
            PurchaseDate = request.PurchaseDate,
            LocationId = request.LocationId,
            AssetCategoryId = request.AssetCategoryId
        };

        _assets.Add(asset);
        await _unitOfWork.SaveChangesAsync(ct);

        var full = await _assets.GetWithDetailsAsync(asset.Id, ct);
        return Result<AssetDto>.Success(MapWithIncludedRefs(full!));
    }

    public async Task<Result<AssetDto>> UpdateAsync(int id, UpdateAssetRequest request, CancellationToken ct = default)
    {
        var asset = await _assets.GetByIdAsync(id, ct);
        if (asset is null)
            return Result<AssetDto>.Failure("Asset not found.");

        var location = await _locations.GetByIdAsync(request.LocationId, ct);
        if (location is null)
            return Result<AssetDto>.Failure("Location not found.");

        var category = await _categories.GetByIdAsync(request.AssetCategoryId, ct);
        if (category is null)
            return Result<AssetDto>.Failure("Asset category not found.");

        asset.Name = request.Name.Trim();
        asset.Manufacturer = request.Manufacturer;
        asset.ModelNumber = request.ModelNumber;
        asset.SerialNumber = request.SerialNumber;
        asset.PurchaseDate = request.PurchaseDate;
        asset.Status = request.Status;
        asset.LocationId = request.LocationId;
        asset.AssetCategoryId = request.AssetCategoryId;

        _assets.Update(asset);
        await _unitOfWork.SaveChangesAsync(ct);

        var full = await _assets.GetWithDetailsAsync(id, ct);
        return Result<AssetDto>.Success(MapWithIncludedRefs(full!));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var asset = await _assets.GetByIdAsync(id, ct);
        if (asset is null)
            return Result.Failure("Asset not found.");

        _assets.Remove(asset);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<byte[]>> GetQrCodeImageAsync(int id, CancellationToken ct = default)
    {
        var asset = await _assets.GetByIdAsync(id, ct);
        if (asset is null)
            return Result<byte[]>.Failure("Asset not found.");

        var url = _publicUrlProvider.BuildAssetReportUrl(asset.QrToken);
        return Result<byte[]>.Success(_qrCodeService.GeneratePng(url));
    }

    public async Task<Result<PublicAssetInfoDto>> GetPublicInfoByQrTokenAsync(Guid qrToken, CancellationToken ct = default)
    {
        var asset = await _assets.GetByQrTokenAsync(qrToken, ct);
        if (asset is null)
            return Result<PublicAssetInfoDto>.Failure("Asset not found.");

        var location = await _locations.GetByIdAsync(asset.LocationId, ct);
        return Result<PublicAssetInfoDto>.Success(new PublicAssetInfoDto(
            asset.Name, asset.Code, location?.Name ?? "", "", asset.Status));
    }

    private async Task<AssetDto?> ToDtoAsync(Asset asset, CancellationToken ct)
    {
        var location = await _locations.GetByIdAsync(asset.LocationId, ct);
        var category = await _categories.GetByIdAsync(asset.AssetCategoryId, ct);
        if (location is null || category is null) return null;

        return new AssetDto(
            asset.Id, asset.Name, asset.Code, asset.Manufacturer, asset.ModelNumber, asset.SerialNumber,
            asset.PurchaseDate, asset.Status, asset.QrToken,
            location.Id, location.Name, location.SiteId, location.Site?.Name ?? "",
            category.Id, category.Name);
    }

    private static AssetDto MapWithIncludedRefs(Asset asset) => new(
        asset.Id, asset.Name, asset.Code, asset.Manufacturer, asset.ModelNumber, asset.SerialNumber,
        asset.PurchaseDate, asset.Status, asset.QrToken,
        asset.Location.Id, asset.Location.Name, asset.Location.SiteId, asset.Location.Site?.Name ?? "",
        asset.AssetCategory.Id, asset.AssetCategory.Name);
}
