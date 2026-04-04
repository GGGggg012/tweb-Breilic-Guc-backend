using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace eAviaSales.Api.Filters
{
    /// <summary>
    /// ActionFilterAttribute для ограничения доступа к методам только для роли Admin.
    /// Используется как [AdminMod] перед методом или классом контроллера.
    /// </summary>
    public class AdminModAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var user = context.HttpContext.User;

            if (!user.Identity?.IsAuthenticated ?? true)
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    message = "Authentication required"
                });
                return;
            }

            var role = user.FindFirstValue(ClaimTypes.Role);
            if (!string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                context.Result = new ObjectResult(new
                {
                    message = "Access denied. Admin role required."
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
