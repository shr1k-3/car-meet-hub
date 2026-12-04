namespace CarMeetHub.Web.ViewModels.Cars
{
    public class CarListItemViewModel
    {
        public int Id { get; set; }

        public string BrandName { get; set; } = null!;

        public string Model { get; set; } = null!;

        public int Year { get; set; }

        public int Horsepower { get; set; }

        public string Color { get; set; } = null!;

        public string? ImageUrl { get; set; }

        public string OwnerName { get; set; } = null!;

        public string FullName => $"{this.BrandName} {this.Model}";
    }
}
