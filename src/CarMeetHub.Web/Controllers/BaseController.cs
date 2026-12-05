using CarMeetHub.Web.Infrastructure.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using static CarMeetHub.Common.GlobalConstants;

namespace CarMeetHub.Web.Controllers
{
    /// <summary>
    /// Common functionality for all MVC controllers.
    /// Every action requires a logged-in user unless marked with [AllowAnonymous].
    /// </summary>
    [Authorize]
    public abstract class BaseController : Controller
    {
        protected string CurrentUserId
            => this.User.GetId() ?? throw new InvalidOperationException("The user is not authenticated.");

        protected string? CurrentUserIdOrNull => this.User.GetId();

        protected bool IsAdmin => this.User.IsAdmin();

        protected void SetSuccessMessage(string message)
            => this.TempData[SuccessMessageKey] = message;

        protected void SetErrorMessage(string message)
            => this.TempData[ErrorMessageKey] = message;
    }
}
