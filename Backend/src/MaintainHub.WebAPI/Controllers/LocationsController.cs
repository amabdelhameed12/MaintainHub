using MaintainHub.Application.DTOs.Locations;
using MaintainHub.Application.Interfaces;
using MaintainHub.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintainHub.WebAPI.Controllers;

[ApiController]
[Route("api/locations")]
[Authorize]
public class LocationsController : ControllerBase
{
    private readonly ILocationService _locationService;

    public LocationsController(ILocationService locationService)
    {
        _locationService = locationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? siteId, CancellationToken ct) =>
        (await _locationService.GetAllAsync(siteId, ct)).ToActionResult();

    [HttpPost]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Create(CreateLocationRequest request, CancellationToken ct) =>
        (await _locationService.CreateAsync(request, ct)).ToActionResult();

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Update(int id, UpdateLocationRequest request, CancellationToken ct) =>
        (await _locationService.UpdateAsync(id, request, ct)).ToActionResult();

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        (await _locationService.DeleteAsync(id, ct)).ToActionResult();
}
