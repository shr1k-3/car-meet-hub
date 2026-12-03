using CarMeetHub.Web.ViewModels.Cars;
using CarMeetHub.Web.ViewModels.Common;

namespace CarMeetHub.Services.Contracts
{
    public interface ICarService
    {
        Task<PagedResult<CarListItemViewModel>> GetAllAsync(CarFilterModel filter);

        Task<IEnumerable<CarListItemViewModel>> GetByOwnerAsync(string ownerId);

        Task<CarDetailsViewModel?> GetDetailsAsync(int id);

        Task<CarFormModel> GetForEditAsync(int id, string userId, bool isAdmin);

        Task<int> CreateAsync(CarFormModel model, string ownerId);

        Task UpdateAsync(int id, CarFormModel model, string userId, bool isAdmin);

        Task DeleteAsync(int id, string userId, bool isAdmin);
    }
}
