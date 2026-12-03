using CarMeetHub.Data.Models;

namespace CarMeetHub.Data.Seeding
{
    public class CarsSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.Cars.Any())
            {
                return;
            }

            var brands = dbContext.Brands.ToDictionary(b => b.Name, b => b.Id);
            var users = dbContext.Users.ToDictionary(u => u.Email!, u => u.Id);

            var cars = new List<Car>
            {
                Create(brands["Mercedes-Benz"], users["ivan@carmeethub.bg"], "SLK 230 Kompressor (R170)", 2001, 197, "Сребрист",
                    "Кабрио с твърд сгъваем покрив. Чип тунинг, спортен ауспух и окачване H&R."),
                Create(brands["BMW"], users["ivan@carmeethub.bg"], "M3 (E46)", 2004, 343, "Син",
                    "Класика с атмосферен S54. Пазен за пистови дни."),
                Create(brands["Nissan"], users["maria@carmeethub.bg"], "Silvia S15", 2000, 250, "Бял",
                    "Дрифт проект: хидравлична ръчна, ъглов кит и бъкет седалки."),
                Create(brands["Toyota"], users["maria@carmeethub.bg"], "GR86", 2023, 234, "Червен",
                    "Ежедневен автомобил за планински пътища."),
                Create(brands["Subaru"], users["georgi@carmeethub.bg"], "Impreza WRX STI", 2006, 280, "Син",
                    "Боксер мотор, задвижване 4x4 и много turbo звуци."),
                Create(brands["Porsche"], users["georgi@carmeethub.bg"], "911 Carrera (996)", 1999, 300, "Черен",
                    "Първото водно охлаждано 911. Оригинално състояние."),
                Create(brands["Audi"], users["admin@carmeethub.bg"], "RS4 Avant (B7)", 2007, 420, "Сив",
                    "V8 с високи обороти и място за целия багаж."),
                Create(brands["Mazda"], users["admin@carmeethub.bg"], "MX-5 (NA)", 1992, 115, "Червен",
                    "Изскачащи фарове и чисто удоволствие от шофирането."),
                Create(brands["Honda"], users["ivan@carmeethub.bg"], "Civic Type R (EP3)", 2003, 200, "Бял",
                    "VTEC kicked in, yo."),
                Create(brands["Lada"], users["georgi@carmeethub.bg"], "2101", 1978, 64, "Бежов",
                    "Жигула в перфектно оригинално състояние – ретро гордост."),
            };

            await dbContext.Cars.AddRangeAsync(cars);
        }

        private static Car Create(
            int brandId, string ownerId, string model, int year, int horsepower, string color, string description)
            => new()
            {
                BrandId = brandId,
                OwnerId = ownerId,
                Model = model,
                Year = year,
                Horsepower = horsepower,
                Color = color,
                Description = description,
            };
    }
}
