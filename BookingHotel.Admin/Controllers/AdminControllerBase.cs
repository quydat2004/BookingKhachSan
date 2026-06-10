using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookingHotel.Admin.Controllers;

public abstract class AdminControllerBase : Controller
{
    protected string? AdminToken => HttpContext.Session.GetString("AdminToken");

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (string.IsNullOrWhiteSpace(AdminToken))
        {
            context.Result = RedirectToAction("Login", "Account", new { returnUrl = Request.Path + Request.QueryString });
            return;
        }

        base.OnActionExecuting(context);
    }
}
