using CarMeetHub.Data.Models;
using CarMeetHub.Data.Models.Enums;

namespace CarMeetHub.Data.Seeding
{
    public class MeetsSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.CarMeets.Any())
            {
                return;
            }

            var cities = dbContext.Cities.ToDictionary(c => c.Name, c => c.Id);
            var users = dbContext.Users.ToDictionary(u => u.Email!, u => u.Id);
            var today = DateTime.Today;

            var ivan = users["ivan@carmeethub.bg"];
            var maria = users["maria@carmeethub.bg"];
            var georgi = users["georgi@carmeethub.bg"];
            var admin = users["admin@carmeethub.bg"];

            var meets = new List<CarMeet>
            {
                Create("Неделно кафе с коли – Южен парк", MeetType.CarsAndCoffee, cities["София"], ivan,
                    "Паркинг до Южен парк, бул. „България“", today.AddDays(3).AddHours(10), 40,
                    "Спокойна неделна сутрин с кафе и интересни автомобили. Всички марки и епохи са добре дошли!"),
                Create("Круиз по Черноморието", MeetType.Cruise, cities["Варна"], maria,
                    "Морска гара Варна", today.AddDays(10).AddHours(9), 25,
                    "Колона от Варна до Бургас по крайбрежния път с почивки на гледки. Тръгваме точно в 9:00."),
                Create("Пистов ден – писта Сливница", MeetType.TrackDay, cities["София"], georgi,
                    "Писта Сливница", today.AddDays(14).AddHours(8), 30,
                    "Свободни сесии по 20 минути, инструктори и техническа проверка преди старта. Каска задължително."),
                Create("Ретро изложение в Стария град", MeetType.Show, cities["Пловдив"], admin,
                    "Площад „Централен“", today.AddDays(21).AddHours(11), 100,
                    "Изложение на класически и ретро автомобили, произведени преди 2000 г. Награди за най-добре запазен автомобил."),
                Create("Дрифт тренировка – Бургас", MeetType.Drift, cities["Бургас"], maria,
                    "Летище Бургас – затворен терен", today.AddDays(7).AddHours(13), 20,
                    "Тренировка за начинаещи и напреднали. Задължителни са каска и стабилни гуми."),
                Create("Нощна разходка из Русе", MeetType.Cruise, cities["Русе"], ivan,
                    "Дунав мост, паркинг", today.AddDays(5).AddHours(21), 15,
                    "Бавна нощна обиколка из града, след това снимки на кея."),
                Create("JDM среща Стара Загора", MeetType.CarsAndCoffee, cities["Стара Загора"], georgi,
                    "Паркинг мол Галерия", today.AddDays(12).AddHours(18), 50,
                    "Среща за любители на японските автомобили. Носете добро настроение!"),
                Create("Германска класика", MeetType.Show, cities["Велико Търново"], ivan,
                    "Паркинг под Царевец", today.AddDays(30).AddHours(10), 60,
                    "Mercedes, BMW, Audi, Porsche и VW отпреди 2005 г. Снимки с крепостта на заден фон."),
                Create("Планински круиз – Беклемето", MeetType.Cruise, cities["Плевен"], georgi,
                    "Бензиностанция на изхода на Плевен", today.AddDays(18).AddHours(8), 12,
                    "Маршрут през прохода Беклемето с обяд в Троян."),
                Create("Кафе и коли – Шумен", MeetType.CarsAndCoffee, cities["Шумен"], maria,
                    "Паркинг пред Шуменската пивоварна", today.AddDays(9).AddHours(10), 30,
                    "Малка местна среща – идеална за нови членове на общността."),
                Create("Пистов ден – Сере", MeetType.TrackDay, cities["Благоевград"], admin,
                    "Тръгване от бензиностанция до Благоевград", today.AddDays(40).AddHours(6), 20,
                    "Организирано пътуване до писта Сере в Гърция. Местата са ограничени."),
                Create("Зимна среща в София (архив)", MeetType.CarsAndCoffee, cities["София"], ivan,
                    "Паркинг на НДК", today.AddDays(-20).AddHours(11), 40,
                    "Минала среща – остава за история и коментари."),
                Create("Пролетно изложение (архив)", MeetType.Show, cities["Варна"], maria,
                    "Морската градина", today.AddDays(-60).AddHours(12), 80,
                    "Минало изложение с над 60 автомобила."),
            };

            // A few attendances so that counters and "joined" states are visible
            var attendanceMap = new (int MeetIndex, string UserId)[]
            {
                (0, maria), (0, georgi), (0, admin),
                (1, ivan), (1, georgi),
                (2, ivan), (2, admin),
                (3, ivan), (3, maria), (3, georgi),
                (4, georgi),
                (6, ivan), (6, maria),
                (11, maria), (11, georgi),
            };

            foreach (var (meetIndex, userId) in attendanceMap)
            {
                meets[meetIndex].Attendances.Add(new MeetAttendance { UserId = userId });
            }

            await dbContext.CarMeets.AddRangeAsync(meets);
        }

        private static CarMeet Create(
            string title,
            MeetType type,
            int cityId,
            string organizerId,
            string address,
            DateTime startsOn,
            int maxAttendees,
            string description)
            => new()
            {
                Title = title,
                Type = type,
                CityId = cityId,
                OrganizerId = organizerId,
                Address = address,
                StartsOn = startsOn,
                MaxAttendees = maxAttendees,
                Description = description,
            };
    }
}
