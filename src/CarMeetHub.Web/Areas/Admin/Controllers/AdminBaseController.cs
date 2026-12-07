using CarMeetHub.Web.Infrastructure.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using static CarMeetHub.Common.GlobalConstants;

namespace CarMeetHub.Web.Areas.Admin.Controllers
{
    /// <summary>
    /// Every controller in the Admin area inherits this class and is therefore
    /// accessible only for users in the Administrator role.
    /// </summary>
    [Area(AdminAreaName)]
    [Authorize(Roles = AdministratorRoleName)]
    public abstract class AdminBaseController : Controller
    {
        protected string CurrentUserId
            => this.User.GetId() ?? throw new InvalidOperationException("The user is not authenticated.");

        protected void SetSuccessMessage(string message)
            => this.TempData[SuccessMessageKey] = message;

        protected void SetErrorMessage(string message)
            => this.TempData[ErrorMessageKey] = message;
    }
}
