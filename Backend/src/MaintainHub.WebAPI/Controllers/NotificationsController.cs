using MaintainHub.Application.Interfaces;
using MaintainHub.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintainHub.WebAPI.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMine([FromQuery] bool onlyUnread, CancellationToken ct)
    {
        var result = await _notificationService.GetForUserAsync(this.GetUserId(), onlyUnread, ct);
        return result.Succeeded ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id, CancellationToken ct) =>
        (await _notificationService.MarkAsReadAsync(id, this.GetUserId(), ct)).ToActionResult();

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken ct) =>
        (await _notificationService.MarkAllAsReadAsync(this.GetUserId(), ct)).ToActionResult();
}
