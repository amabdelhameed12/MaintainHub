using MaintainHub.Application.DTOs.WorkOrders;
using MaintainHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MaintainHub.WebAPI.Controllers;

// Endpoints reached by scanning an asset's QR code. No authentication: anyone
// standing in front of the machine can report a problem.
[ApiController]
[Route("api/public")]
[AllowAnonymous]
[EnableRateLimiting("public")]
public class PublicController : ControllerBase
{
    private readonly IAssetService _assetService;
    private readonly IWorkOrderService _workOrderService;

    public PublicController(IAssetService assetService, IWorkOrderService workOrderService)
    {
        _assetService = assetService;
        _workOrderService = workOrderService;
    }

    [HttpGet("assets/{qrToken:guid}")]
    public async Task<IActionResult> GetAssetInfo(Guid qrToken, CancellationToken ct)
    {
        var result = await _assetService.GetPublicInfoByQrTokenAsync(qrToken, ct);
        return result.Succeeded ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    [HttpPost("work-orders")]
    public async Task<IActionResult> ReportIssue(CreatePublicWorkOrderRequest request, CancellationToken ct)
    {
        var result = await _workOrderService.CreateFromPublicReportAsync(request, ct);
        return result.Succeeded ? Ok(new { result.Value!.Id, result.Value.Title }) : BadRequest(new { error = result.Error });
    }
}
