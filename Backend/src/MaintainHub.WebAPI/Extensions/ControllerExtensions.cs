using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace MaintainHub.WebAPI.Extensions;

public static class ControllerExtensions
{
    public static int GetUserId(this ControllerBase controller)
    {
        var value = controller.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? controller.User.FindFirst("sub")?.Value;
        return int.TryParse(value, out var id) ? id : 0;
    }

    public static string? GetUserName(this ControllerBase controller) =>
        controller.User.FindFirst(ClaimTypes.Name)?.Value;
}
