using MaintainHub.Application.DTOs.Assets;
using MaintainHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintainHub.WebAPI.Controllers;

[ApiController]
[Route("api/assets")]
[Authorize]
public class AssetsController : ControllerBase
{
    private readonly IAssetService _assetService;

    public AssetsController(IAssetService assetService)
    {
        _assetService = assetService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? locationId, [FromQuery] int? categoryId, CancellationToken ct)
    {
        var result = await _assetService.GetAllAsync(locationId, categoryId, ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await _assetService.GetByIdAsync(id, ct);
        return result.Succeeded ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Create(CreateAssetRequest request, CancellationToken ct)
    {
        var result = await _assetService.CreateAsync(request, ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Update(int id, UpdateAssetRequest request, CancellationToken ct)
    {
        var result = await _assetService.UpdateAsync(id, request, ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _assetService.DeleteAsync(id, ct);
        return result.Succeeded ? Ok() : BadRequest(new { error = result.Error });
    }

    [HttpGet("{id:int}/qr-code")]
    public async Task<IActionResult> GetQrCode(int id, CancellationToken ct)
    {
        var result = await _assetService.GetQrCodeImageAsync(id, ct);
        if (!result.Succeeded) return NotFound(new { error = result.Error });
        return File(result.Value!, "image/png");
    }
}
