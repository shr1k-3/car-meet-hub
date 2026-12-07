using CarMeetHub.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace CarMeetHub.Web.Areas.Admin.Controllers
{
    /// <summary>
    /// Moderation of car meets: lists all meets (including soft-deleted) and allows delete / restore.
    /// </summary>
    public class MeetsController : AdminBaseController
    {
        private readonly IMeetService meetService;

        public MeetsController(IMeetService meetService)
        {
            this.meetService = meetService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1)
            => this.View(await this.meetService.GetAllForAdminAsync(page));

        [HttpPost]
        public async Task<IActionResult> Delete(int id, int page = 1)
        {
            await this.meetService.DeleteAsync(id, this.CurrentUserId, isAdmin: true);
            this.SetSuccessMessage("Срещата е скрита (изтрита).");

            return this.RedirectToAction(nameof(this.Index), new { page });
        }

        [HttpPost]
        public async Task<IActionResult> Restore(int id, int page = 1)
        {
            await this.meetService.RestoreAsync(id);
            this.SetSuccessMessage("Срещата е възстановена.");

            return this.RedirectToAction(nameof(this.Index), new { page });
        }
    }
}
