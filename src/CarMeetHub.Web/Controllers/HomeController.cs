using CarMeetHub.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using static CarMeetHub.Common.GlobalConstants;

namespace CarMeetHub.Web.Controllers
{
    [AllowAnonymous]
    public class HomeController : BaseController
    {
        private readonly IMeetService meetService;

        public HomeController(IMeetService meetService)
        {
            this.meetService = meetService;
        }

        public async Task<IActionResult> Index()
        {
            var upcoming = await this.meetService.GetUpcomingAsync(HomeUpcomingMeetsCount);
            return this.View(upcoming);
        }

        public IActionResult About()
            => this.View();
    }
}
