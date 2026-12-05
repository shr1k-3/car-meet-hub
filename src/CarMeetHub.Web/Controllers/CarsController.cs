using CarMeetHub.Services.Contracts;
using CarMeetHub.Services.Exceptions;
using CarMeetHub.Web.ViewModels.Cars;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarMeetHub.Web.Controllers
{
    public class CarsController : BaseController
    {
        private readonly ICarService carService;
        private readonly IBrandService brandService;

        public CarsController(ICarService carService, IBrandService brandService)
        {
            this.carService = carService;
            this.brandService = brandService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] CarFilterModel filter)
        {
            if (!this.ModelState.IsValid)
            {
                filter = new CarFilterModel();
            }

            var model = new CarIndexViewModel
            {
                Result = await this.carService.GetAllAsync(filter),
                Filter = filter,
                Brands = await this.brandService.GetOptionsAsync(),
            };

            return this.View(model);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var model = await this.carService.GetDetailsAsync(id);
            return model == null ? this.NotFound() : this.View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Mine()
            => this.View(await this.carService.GetByOwnerAsync(this.CurrentUserId));

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CarFormModel();
            await this.FillBrandsAsync(model);

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CarFormModel formModel)
        {
            if (!this.ModelState.IsValid)
            {
                await this.FillBrandsAsync(formModel);
                return this.View(formModel);
            }

            try
            {
                var id = await this.carService.CreateAsync(formModel, this.CurrentUserId);
                this.SetSuccessMessage("Автомобилът е добавен в гаража ви.");

                return this.RedirectToAction(nameof(this.Details), new { id });
            }
            catch (ServiceException ex) when (ex is BusinessRuleException or EntityNotFoundException)
            {
                this.ModelState.AddModelError(string.Empty, ex.Message);
                await this.FillBrandsAsync(formModel);
                return this.View(formModel);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var formModel = await this.carService.GetForEditAsync(id, this.CurrentUserId, this.IsAdmin);
            await this.FillBrandsAsync(formModel);

            this.ViewData["CarId"] = id;
            return this.View(formModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CarFormModel formModel)
        {
            this.ViewData["CarId"] = id;

            if (!this.ModelState.IsValid)
            {
                await this.FillBrandsAsync(formModel);
                return this.View(formModel);
            }

            try
            {
                await this.carService.UpdateAsync(id, formModel, this.CurrentUserId, this.IsAdmin);
                this.SetSuccessMessage("Промените са запазени.");

                return this.RedirectToAction(nameof(this.Details), new { id });
            }
            catch (BusinessRuleException ex)
            {
                this.ModelState.AddModelError(string.Empty, ex.Message);
                await this.FillBrandsAsync(formModel);
                return this.View(formModel);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await this.carService.GetDetailsAsync(id);

            if (model == null)
            {
                return this.NotFound();
            }

            if (model.OwnerId != this.CurrentUserId && !this.IsAdmin)
            {
                return this.Forbid();
            }

            return this.View(model);
        }

        [HttpPost]
        [ActionName(nameof(Delete))]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await this.carService.DeleteAsync(id, this.CurrentUserId, this.IsAdmin);
            this.SetSuccessMessage("Автомобилът е премахнат от гаража.");

            return this.RedirectToAction(nameof(this.Mine));
        }

        private async Task FillBrandsAsync(CarFormModel model)
            => model.Brands = await this.brandService.GetOptionsAsync();
    }
}
