using MaintainHub.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace MaintainHub.WebAPI.Extensions;

public static class ResultExtensions
{
    public static ActionResult<T> ToActionResult<T>(this Result<T> result)
    {
        if (result.Succeeded) return new OkObjectResult(result.Value);
        return new BadRequestObjectResult(new { error = result.Error });
    }

    public static IActionResult ToActionResult(this Result result)
    {
        if (result.Succeeded) return new OkResult();
        return new BadRequestObjectResult(new { error = result.Error });
    }
}
