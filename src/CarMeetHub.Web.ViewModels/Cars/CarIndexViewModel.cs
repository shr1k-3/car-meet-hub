using CarMeetHub.Web.ViewModels.Common;

namespace CarMeetHub.Web.ViewModels.Cars
{
    public class CarIndexViewModel
    {
        public CarFilterModel Filter { get; set; } = new();

        public PagedResult<CarListItemViewModel> Result { get; set; } = null!;

        public IEnumerable<OptionViewModel> Brands { get; set; } = new List<OptionViewModel>();
    }
}
