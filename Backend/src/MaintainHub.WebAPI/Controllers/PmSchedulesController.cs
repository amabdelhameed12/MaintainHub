using MaintainHub.Application.DTOs.PmSchedules;
using MaintainHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintainHub.WebAPI.Controllers;

[ApiController]
[Route("api/pm-schedules")]
[Authorize(Roles = "Admin,Supervisor")]
public class PmSchedulesController : ControllerBase
{
    private readonly IPmScheduleService _pmScheduleService;

    public PmSchedulesController(IPmScheduleService pmScheduleService)
    {
        _pmScheduleService = pmScheduleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _pmScheduleService.GetAllAsync(ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePmScheduleRequest request, CancellationToken ct)
    {
        var result = await _pmScheduleService.CreateAsync(request, ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdatePmScheduleRequest request, CancellationToken ct)
    {
        var result = await _pmScheduleService.UpdateAsync(id, request, ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _pmScheduleService.DeleteAsync(id, ct);
        return result.Succeeded ? Ok() : BadRequest(new { error = result.Error });
    }
}
