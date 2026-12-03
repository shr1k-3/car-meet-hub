using CarMeetHub.Data.Models;

namespace CarMeetHub.Data.Seeding
{
    public class BrandsSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.Brands.Any())
            {
                return;
            }

            var brands = new (string Name, string Country)[]
            {
                ("Mercedes-Benz", "Германия"),
                ("BMW", "Германия"),
                ("Audi", "Германия"),
                ("Porsche", "Германия"),
                ("Volkswagen", "Германия"),
                ("Toyota", "Япония"),
                ("Nissan", "Япония"),
                ("Honda", "Япония"),
                ("Mazda", "Япония"),
                ("Subaru", "Япония"),
                ("Ford", "САЩ"),
                ("Chevrolet", "САЩ"),
                ("Alfa Romeo", "Италия"),
                ("Ferrari", "Италия"),
                ("Lada", "Русия"),
            };

            await dbContext.Brands.AddRangeAsync(
                brands.Select(b => new Brand { Name = b.Name, Country = b.Country }));
        }
    }
}
