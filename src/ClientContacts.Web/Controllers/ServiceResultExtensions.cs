using ClientContacts.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientContacts.Web.Controllers;

internal static class ServiceResultExtensions
{
    /// <summary>
    /// Turns a failed service result into 404, or 400 with the error under its field name
    /// ({"errors": {"Email": ["..."]}}), the same shape as attribute validation errors.
    /// </summary>
    public static IActionResult ToErrorResult<T>(this Controller controller, ServiceResult<T> result)
    {
        if (result.Status == ServiceStatus.NotFound)
        {
            return controller.NotFound();
        }

        controller.ModelState.AddModelError(result.Field!, result.Error!);
        return controller.ValidationProblem(controller.ModelState);
    }

    public static IActionResult ToActionResult(this Controller controller, ServiceStatus status) =>
        status == ServiceStatus.Ok ? controller.NoContent() : controller.NotFound();
}
