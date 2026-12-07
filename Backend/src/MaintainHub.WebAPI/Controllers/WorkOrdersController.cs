using MaintainHub.Application.DTOs.WorkOrders;
using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Enums;
using MaintainHub.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintainHub.WebAPI.Controllers;

[ApiController]
[Route("api/work-orders")]
[Authorize]
public class WorkOrdersController : ControllerBase
{
    private readonly IWorkOrderService _workOrderService;

    public WorkOrdersController(IWorkOrderService workOrderService)
    {
        _workOrderService = workOrderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetFiltered([FromQuery] WorkOrderFilter filter, CancellationToken ct)
    {
        var result = await _workOrderService.GetFilteredAsync(filter, ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await _workOrderService.GetByIdAsync(id, ct);
        return result.Succeeded ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateWorkOrderRequest request, CancellationToken ct)
    {
        var result = await _workOrderService.CreateAsync(request, this.GetUserId(), ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id:int}/assign")]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Assign(int id, AssignWorkOrderRequest request, CancellationToken ct)
    {
        var result = await _workOrderService.AssignAsync(id, request, this.GetUserName(), ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id:int}/start")]
    public async Task<IActionResult> Start(int id, CancellationToken ct)
    {
        var result = await _workOrderService.StartAsync(id, this.GetUserName(), ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id:int}/hold")]
    public async Task<IActionResult> Hold(int id, CancellationToken ct)
    {
        var result = await _workOrderService.HoldAsync(id, this.GetUserName(), ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id, CompleteWorkOrderRequest request, CancellationToken ct)
    {
        var result = await _workOrderService.CompleteAsync(id, request, this.GetUserName(), ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id:int}/close")]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Close(int id, CancellationToken ct)
    {
        var result = await _workOrderService.CloseAsync(id, this.GetUserName(), ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id:int}/reject")]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Reject(int id, RejectWorkOrderRequest request, CancellationToken ct)
    {
        var result = await _workOrderService.RejectAsync(id, request, this.GetUserName(), ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id:int}/cancel")]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        var result = await _workOrderService.CancelAsync(id, this.GetUserName(), ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id:int}/comments")]
    public async Task<IActionResult> AddComment(int id, AddWorkOrderCommentRequest request, CancellationToken ct)
    {
        var result = await _workOrderService.AddCommentAsync(id, request, this.GetUserId(), ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id:int}/attachments")]
    [RequestSizeLimit(20_000_000)]
    public async Task<IActionResult> AddAttachment(int id, IFormFile file, [FromForm] AttachmentKind kind, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var result = await _workOrderService.AddAttachmentAsync(id, stream, file.FileName, file.ContentType, kind, ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }
}
