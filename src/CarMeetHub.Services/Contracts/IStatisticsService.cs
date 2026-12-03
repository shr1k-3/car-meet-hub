using CarMeetHub.Web.ViewModels.Admin;

namespace CarMeetHub.Services.Contracts
{
    public interface IStatisticsService
    {
        Task<DashboardViewModel> GetDashboardAsync();
    }
}
