using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.Assets;

namespace MaintainHub.Application.Interfaces;

public interface IAssetService
{
    Task<Result<List<AssetDto>>> GetAllAsync(int? locationId, int? categoryId, CancellationToken ct = default);
    Task<Result<AssetDto>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<AssetDto>> CreateAsync(CreateAssetRequest request, CancellationToken ct = default);
    Task<Result<AssetDto>> UpdateAsync(int id, UpdateAssetRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
    Task<Result<byte[]>> GetQrCodeImageAsync(int id, CancellationToken ct = default);
    Task<Result<PublicAssetInfoDto>> GetPublicInfoByQrTokenAsync(Guid qrToken, CancellationToken ct = default);
}
