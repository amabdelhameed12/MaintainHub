namespace MaintainHub.Application.Interfaces;

// Builds the public-facing URL that gets encoded into an asset's QR code,
// e.g. https://maintainhub.example.com/r/{qrToken}
public interface IPublicUrlProvider
{
    string BuildAssetReportUrl(Guid qrToken);
}
