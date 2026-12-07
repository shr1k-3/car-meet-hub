using CarMeetHub.Services.Contracts;
using CarMeetHub.Services.Exceptions;
using CarMeetHub.Web.ViewModels.Brands;
using Microsoft.AspNetCore.Mvc;

namespace CarMeetHub.Web.Areas.Admin.Controllers
{
    public class BrandsController : AdminBaseController
    {
        private readonly IBrandService brandService;

        public BrandsController(IBrandService brandService)
        {
            this.brandService = brandService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
            => this.View(await this.brandService.GetAllAsync());

        [HttpGet]
        public IActionResult Create()
            => this.View(new BrandFormModel());

        [HttpPost]
        public async Task<IActionResult> Create(BrandFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            try
            {
                await this.brandService.CreateAsync(model);
                this.SetSuccessMessage($"Марката „{model.Name}“ е добавена.");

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
            var model = await this.brandService.GetForEditAsync(id);

            if (model == null)
            {
                return this.NotFound();
            }

            this.ViewData["BrandId"] = id;
            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, BrandFormModel model)
        {
            this.ViewData["BrandId"] = id;

            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            try
            {
                await this.brandService.UpdateAsync(id, model);
                this.SetSuccessMessage("Марката е обновена.");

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
                await this.brandService.DeleteAsync(id);
                this.SetSuccessMessage("Марката е изтрита.");
            }
            catch (BusinessRuleException ex)
            {
                this.SetErrorMessage(ex.Message);
            }

            return this.RedirectToAction(nameof(this.Index));
        }
    }
}
