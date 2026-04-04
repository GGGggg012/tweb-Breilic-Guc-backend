using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace eAviaSales.Api.Filters
{
    /// <summary>
    /// ActionFilterAttribute для ограничения доступа только для авторизованных пользователей.
    /// Используется как [UserMod] перед методом или классом контроллера.
    /// </summary>
    public class UserModAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var user = context.HttpContext.User;

            if (!user.Identity?.IsAuthenticated ?? true)
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    message = "Authentication required. Please login."
                });
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
