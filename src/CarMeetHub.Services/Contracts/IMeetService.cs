using CarMeetHub.Web.ViewModels.Admin;
using CarMeetHub.Web.ViewModels.Common;
using CarMeetHub.Web.ViewModels.Meets;

namespace CarMeetHub.Services.Contracts
{
    public interface IMeetService
    {
        Task<PagedResult<MeetListItemViewModel>> GetAllAsync(MeetFilterModel filter);

        Task<IEnumerable<MeetListItemViewModel>> GetUpcomingAsync(int count);

        Task<MeetDetailsViewModel?> GetDetailsAsync(int id, string? currentUserId);

        Task<MyMeetsViewModel> GetMyMeetsAsync(string userId);

        Task<MeetFormModel> GetForEditAsync(int id, string userId, bool isAdmin);

        Task<int> CreateAsync(MeetFormModel model, string organizerId);

        Task UpdateAsync(int id, MeetFormModel model, string userId, bool isAdmin);

        Task DeleteAsync(int id, string userId, bool isAdmin);

        Task JoinAsync(int meetId, string userId);

        Task LeaveAsync(int meetId, string userId);

        Task<PagedResult<AdminMeetViewModel>> GetAllForAdminAsync(int page);

        Task RestoreAsync(int id);
    }
}
