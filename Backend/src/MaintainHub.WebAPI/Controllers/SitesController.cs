using MaintainHub.Application.DTOs.Sites;
using MaintainHub.Application.Interfaces;
using MaintainHub.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintainHub.WebAPI.Controllers;

[ApiController]
[Route("api/sites")]
[Authorize]
public class SitesController : ControllerBase
{
    private readonly ISiteService _siteService;

    public SitesController(ISiteService siteService)
    {
        _siteService = siteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => (await _siteService.GetAllAsync(ct)).ToActionResult();

    [HttpPost]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Create(CreateSiteRequest request, CancellationToken ct) =>
        (await _siteService.CreateAsync(request, ct)).ToActionResult();

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Update(int id, UpdateSiteRequest request, CancellationToken ct) =>
        (await _siteService.UpdateAsync(id, request, ct)).ToActionResult();

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        (await _siteService.DeleteAsync(id, ct)).ToActionResult();
}
