using CarMeetHub.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace CarMeetHub.Web.Areas.Admin.Controllers
{
    public class DashboardController : AdminBaseController
    {
        private readonly IStatisticsService statisticsService;

        public DashboardController(IStatisticsService statisticsService)
        {
            this.statisticsService = statisticsService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
            => this.View(await this.statisticsService.GetDashboardAsync());
    }
}
