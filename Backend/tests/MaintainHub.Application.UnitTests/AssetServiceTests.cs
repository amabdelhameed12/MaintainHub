using FluentAssertions;
using MaintainHub.Application.DTOs.Assets;
using MaintainHub.Application.Interfaces;
using MaintainHub.Application.Services;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Repositories;
using Moq;
using Xunit;

namespace MaintainHub.Application.UnitTests;

public class AssetServiceTests
{
    private readonly Mock<IAssetRepository> _assets = new();
    private readonly Mock<IRepository<Location>> _locations = new();
    private readonly Mock<IRepository<AssetCategory>> _categories = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IQrCodeService> _qrCodeService = new();
    private readonly Mock<IPublicUrlProvider> _publicUrlProvider = new();
    private readonly AssetService _sut;

    public AssetServiceTests()
    {
        _sut = new AssetService(_assets.Object, _locations.Object, _categories.Object,
            _unitOfWork.Object, _qrCodeService.Object, _publicUrlProvider.Object);
    }

    [Fact]
    public async Task CreateAsync_rejects_duplicate_code()
    {
        _assets.Setup(a => a.CodeExistsAsync("HVAC-001", null, default)).ReturnsAsync(true);

        var result = await _sut.CreateAsync(
            new CreateAssetRequest("Rooftop Unit", "HVAC-001", null, null, null, null, 1, 1));

        result.Succeeded.Should().BeFalse();
        result.Error.Should().Contain("already exists");
    }

    [Fact]
    public async Task CreateAsync_rejects_unknown_location()
    {
        _assets.Setup(a => a.CodeExistsAsync("HVAC-002", null, default)).ReturnsAsync(false);
        _locations.Setup(l => l.GetByIdAsync(99, default)).ReturnsAsync((Location?)null);

        var result = await _sut.CreateAsync(
            new CreateAssetRequest("Rooftop Unit", "HVAC-002", null, null, null, null, 99, 1));

        result.Succeeded.Should().BeFalse();
        result.Error.Should().Contain("Location");
    }

    [Fact]
    public async Task GetQrCodeImageAsync_builds_png_from_public_url()
    {
        var asset = new Asset { Id = 5, QrToken = Guid.NewGuid(), Name = "Unit", Code = "X-1" };
        _assets.Setup(a => a.GetByIdAsync(5, default)).ReturnsAsync(asset);
        _publicUrlProvider.Setup(p => p.BuildAssetReportUrl(asset.QrToken)).Returns("https://app/r/token");
        _qrCodeService.Setup(q => q.GeneratePng("https://app/r/token", 10)).Returns(new byte[] { 1, 2, 3 });

        var result = await _sut.GetQrCodeImageAsync(5);

        result.Succeeded.Should().BeTrue();
        result.Value.Should().Equal(1, 2, 3);
    }
}
