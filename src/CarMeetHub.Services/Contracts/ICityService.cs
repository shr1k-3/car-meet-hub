using CarMeetHub.Web.ViewModels.Cities;
using CarMeetHub.Web.ViewModels.Common;

namespace CarMeetHub.Services.Contracts
{
    public interface ICityService
    {
        Task<IEnumerable<CityViewModel>> GetAllAsync();

        Task<IEnumerable<OptionViewModel>> GetOptionsAsync();

        Task<CityFormModel?> GetForEditAsync(int id);

        Task<bool> ExistsAsync(int id);

        Task<int> CreateAsync(CityFormModel model);

        Task UpdateAsync(int id, CityFormModel model);

        Task DeleteAsync(int id);
    }
}
