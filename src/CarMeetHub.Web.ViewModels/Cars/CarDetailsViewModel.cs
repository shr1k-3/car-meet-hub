namespace CarMeetHub.Web.ViewModels.Cars
{
    public class CarDetailsViewModel : CarListItemViewModel
    {
        public string? Description { get; set; }

        public string OwnerId { get; set; } = null!;

        public string BrandCountry { get; set; } = null!;

        public DateTime CreatedOn { get; set; }
    }
}
