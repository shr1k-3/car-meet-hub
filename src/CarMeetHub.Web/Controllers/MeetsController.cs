using CarMeetHub.Services.Contracts;
using CarMeetHub.Services.Exceptions;
using CarMeetHub.Web.ViewModels.Meets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarMeetHub.Web.Controllers
{
    public class MeetsController : BaseController
    {
        private readonly IMeetService meetService;
        private readonly ICityService cityService;

        public MeetsController(IMeetService meetService, ICityService cityService)
        {
            this.meetService = meetService;
            this.cityService = cityService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] MeetFilterModel filter)
        {
            if (!this.ModelState.IsValid)
            {
                filter = new MeetFilterModel();
            }

            var model = new MeetIndexViewModel
            {
                Result = await this.meetService.GetAllAsync(filter),
                Filter = filter,
                Cities = await this.cityService.GetOptionsAsync(),
            };

            return this.View(model);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var model = await this.meetService.GetDetailsAsync(id, this.CurrentUserIdOrNull);

            if (model == null)
            {
                return this.NotFound();
            }

            return this.View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Mine()
            => this.View(await this.meetService.GetMyMeetsAsync(this.CurrentUserId));

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new MeetFormModel
            {
                StartsOn = DateTime.Today.AddDays(7).AddHours(10),
            };

            await this.FillCitiesAsync(model);
            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(MeetFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                await this.FillCitiesAsync(model);
                return this.View(model);
            }

            try
            {
                var id = await this.meetService.CreateAsync(model, this.CurrentUserId);
                this.SetSuccessMessage("Срещата е създадена успешно.");

                return this.RedirectToAction(nameof(this.Details), new { id });
            }
            catch (ServiceException ex) when (ex is BusinessRuleException or EntityNotFoundException)
            {
                this.ModelState.AddModelError(string.Empty, ex.Message);
                await this.FillCitiesAsync(model);
                return this.View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await this.meetService.GetForEditAsync(id, this.CurrentUserId, this.IsAdmin);
            await this.FillCitiesAsync(model);

            this.ViewData["MeetId"] = id;
            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, MeetFormModel model)
        {
            this.ViewData["MeetId"] = id;

            if (!this.ModelState.IsValid)
            {
                await this.FillCitiesAsync(model);
                return this.View(model);
            }

            try
            {
                await this.meetService.UpdateAsync(id, model, this.CurrentUserId, this.IsAdmin);
                this.SetSuccessMessage("Промените са запазени.");

                return this.RedirectToAction(nameof(this.Details), new { id });
            }
            catch (BusinessRuleException ex)
            {
                this.ModelState.AddModelError(string.Empty, ex.Message);
                await this.FillCitiesAsync(model);
                return this.View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            // Throws if the user is not the organizer (handled by ServiceExceptionFilter)
            await this.meetService.GetForEditAsync(id, this.CurrentUserId, this.IsAdmin);

            var model = await this.meetService.GetDetailsAsync(id, this.CurrentUserId);
            return model == null ? this.NotFound() : this.View(model);
        }

        [HttpPost]
        [ActionName(nameof(Delete))]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await this.meetService.DeleteAsync(id, this.CurrentUserId, this.IsAdmin);
            this.SetSuccessMessage("Срещата е изтрита.");

            return this.RedirectToAction(nameof(this.Mine));
        }

        [HttpPost]
        public async Task<IActionResult> Join(int id)
        {
            try
            {
                await this.meetService.JoinAsync(id, this.CurrentUserId);
                this.SetSuccessMessage("Записахте се за срещата. До скоро!");
            }
            catch (BusinessRuleException ex)
            {
                this.SetErrorMessage(ex.Message);
            }

            return this.RedirectToAction(nameof(this.Details), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> Leave(int id)
        {
            try
            {
                await this.meetService.LeaveAsync(id, this.CurrentUserId);
                this.SetSuccessMessage("Отписахте се от срещата.");
            }
            catch (BusinessRuleException ex)
            {
                this.SetErrorMessage(ex.Message);
            }

            return this.RedirectToAction(nameof(this.Details), new { id });
        }

        private async Task FillCitiesAsync(MeetFormModel model)
            => model.Cities = await this.cityService.GetOptionsAsync();
    }
}
