namespace CarMeetHub.Web.ViewModels.Brands
{
    public class BrandViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Country { get; set; } = null!;

        public int CarsCount { get; set; }
    }
}
