using Microsoft.AspNetCore.Mvc.Filters;

namespace lab1.Guard
{
    public class SessionAuthorizer : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var user = context.HttpContext.Session.GetString("email");
            if (string.IsNullOrEmpty(user))
            {
                context.HttpContext.Response.StatusCode = 401; // Unauthorized
                context.Result = new Microsoft.AspNetCore.Mvc.JsonResult(new { message = "Unauthorized" });
            }
        }
    }
}