using MaintainHub.Domain.Enums;

namespace MaintainHub.Application.DTOs.Assets;

public record AssetDto(
    int Id,
    string Name,
    string Code,
    string? Manufacturer,
    string? ModelNumber,
    string? SerialNumber,
    DateTime? PurchaseDate,
    AssetStatus Status,
    Guid QrToken,
    int LocationId,
    string LocationName,
    int SiteId,
    string SiteName,
    int AssetCategoryId,
    string CategoryName);

public record CreateAssetRequest(
    string Name,
    string Code,
    string? Manufacturer,
    string? ModelNumber,
    string? SerialNumber,
    DateTime? PurchaseDate,
    int LocationId,
    int AssetCategoryId);

public record UpdateAssetRequest(
    string Name,
    string? Manufacturer,
    string? ModelNumber,
    string? SerialNumber,
    DateTime? PurchaseDate,
    AssetStatus Status,
    int LocationId,
    int AssetCategoryId);

// What an anonymous visitor sees after scanning the asset's QR code.
public record PublicAssetInfoDto(string AssetName, string Code, string LocationName, string SiteName, AssetStatus Status);
