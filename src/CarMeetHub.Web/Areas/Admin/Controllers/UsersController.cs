using CarMeetHub.Services.Contracts;
using CarMeetHub.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace CarMeetHub.Web.Areas.Admin.Controllers
{
    public class UsersController : AdminBaseController
    {
        private readonly IUserService userService;

        public UsersController(IUserService userService)
        {
            this.userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search)
        {
            this.ViewData["Search"] = search;
            return this.View(await this.userService.GetAllAsync(search));
        }

        [HttpPost]
        public async Task<IActionResult> MakeAdmin(string id)
            => await this.ChangeRoleAsync(id, true, "Потребителят получи администраторски права.");

        [HttpPost]
        public async Task<IActionResult> RemoveAdmin(string id)
            => await this.ChangeRoleAsync(id, false, "Администраторските права са премахнати.");

        private async Task<IActionResult> ChangeRoleAsync(string id, bool makeAdmin, string successMessage)
        {
            try
            {
                await this.userService.SetAdministratorAsync(id, makeAdmin, this.CurrentUserId);
                this.SetSuccessMessage(successMessage);
            }
            catch (BusinessRuleException ex)
            {
                this.SetErrorMessage(ex.Message);
            }

            return this.RedirectToAction(nameof(this.Index));
        }
    }
}
