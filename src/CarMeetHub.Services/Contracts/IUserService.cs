using CarMeetHub.Web.ViewModels.Admin;

namespace CarMeetHub.Services.Contracts
{
    public interface IUserService
    {
        Task<IEnumerable<UserViewModel>> GetAllAsync(string? searchTerm);

        Task SetAdministratorAsync(string userId, bool makeAdministrator, string currentUserId);
    }
}
