

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AdminPanel.Filters;


public class AdminSessionAuthorizeAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var token = context.HttpContext.Session.GetString("ApiToken");
        if (string.IsNullOrWhiteSpace(token))
        {
            var returnUrl = context.HttpContext.Request.Path+context.HttpContext.Request.QueryString;
            context.Result = new RedirectToActionResult("Login","Account",new { returnUrl });
            return;
        }
       base.OnActionExecuting(context);
    }
}