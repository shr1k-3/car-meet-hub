using CarMeetHub.Services.Contracts;
using CarMeetHub.Services.Exceptions;
using CarMeetHub.Web.ViewModels.Cities;
using Microsoft.AspNetCore.Mvc;

namespace CarMeetHub.Web.Areas.Admin.Controllers
{
    public class CitiesController : AdminBaseController
    {
        private readonly ICityService cityService;

        public CitiesController(ICityService cityService)
        {
            this.cityService = cityService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
            => this.View(await this.cityService.GetAllAsync());

        [HttpGet]
        public IActionResult Create()
            => this.View(new CityFormModel());

        [HttpPost]
        public async Task<IActionResult> Create(CityFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            try
            {
                await this.cityService.CreateAsync(model);
                this.SetSuccessMessage($"Градът „{model.Name}“ е добавен.");

                return this.RedirectToAction(nameof(this.Index));
            }
            catch (BusinessRuleException ex)
            {
                this.ModelState.AddModelError(nameof(model.Name), ex.Message);
                return this.View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await this.cityService.GetForEditAsync(id);

            if (model == null)
            {
                return this.NotFound();
            }

            this.ViewData["CityId"] = id;
            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CityFormModel model)
        {
            this.ViewData["CityId"] = id;

            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            try
            {
                await this.cityService.UpdateAsync(id, model);
                this.SetSuccessMessage("Градът е обновен.");

                return this.RedirectToAction(nameof(this.Index));
            }
            catch (BusinessRuleException ex)
            {
                this.ModelState.AddModelError(nameof(model.Name), ex.Message);
                return this.View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await this.cityService.DeleteAsync(id);
                this.SetSuccessMessage("Градът е изтрит.");
            }
            catch (BusinessRuleException ex)
            {
                this.SetErrorMessage(ex.Message);
            }

            return this.RedirectToAction(nameof(this.Index));
        }
    }
}
