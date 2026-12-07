using MaintainHub.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace MaintainHub.Infrastructure;

public class PublicUrlOptions
{
    public const string SectionName = "PublicUrls";

    public string FrontendBaseUrl { get; set; } = "https://localhost:4200";
}

public class PublicUrlProvider : IPublicUrlProvider
{
    private readonly PublicUrlOptions _options;

    public PublicUrlProvider(IOptions<PublicUrlOptions> options)
    {
        _options = options.Value;
    }

    public string BuildAssetReportUrl(Guid qrToken) =>
        $"{_options.FrontendBaseUrl.TrimEnd('/')}/r/{qrToken}";
}
