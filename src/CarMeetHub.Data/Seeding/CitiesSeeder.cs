using CarMeetHub.Data.Models;

namespace CarMeetHub.Data.Seeding
{
    public class CitiesSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.Cities.Any())
            {
                return;
            }

            var cities = new[]
            {
                "София", "Пловдив", "Варна", "Бургас", "Русе",
                "Стара Загора", "Плевен", "Велико Търново", "Шумен", "Благоевград",
            };

            await dbContext.Cities.AddRangeAsync(cities.Select(name => new City { Name = name }));
        }
    }
}
