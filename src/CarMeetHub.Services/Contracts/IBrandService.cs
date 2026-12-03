using CarMeetHub.Web.ViewModels.Brands;
using CarMeetHub.Web.ViewModels.Common;

namespace CarMeetHub.Services.Contracts
{
    public interface IBrandService
    {
        Task<IEnumerable<BrandViewModel>> GetAllAsync();

        Task<IEnumerable<OptionViewModel>> GetOptionsAsync();

        Task<BrandFormModel?> GetForEditAsync(int id);

        Task<bool> ExistsAsync(int id);

        Task<int> CreateAsync(BrandFormModel model);

        Task UpdateAsync(int id, BrandFormModel model);

        Task DeleteAsync(int id);
    }
}
