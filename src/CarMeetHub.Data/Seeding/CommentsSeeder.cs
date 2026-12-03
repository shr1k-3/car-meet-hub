using CarMeetHub.Data.Models;

namespace CarMeetHub.Data.Seeding
{
    public class CommentsSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.Comments.Any())
            {
                return;
            }

            var users = dbContext.Users.ToDictionary(u => u.Email!, u => u.Id);
            var meets = dbContext.CarMeets
                .OrderBy(m => m.Id)
                .Select(m => m.Id)
                .ToList();

            if (meets.Count < 3)
            {
                return;
            }

            var comments = new List<Comment>
            {
                new() { MeetId = meets[0], AuthorId = users["maria@carmeethub.bg"], Content = "Ще дойда със Silvia-та! Има ли място за паркиране на групи?" },
                new() { MeetId = meets[0], AuthorId = users["ivan@carmeethub.bg"], Content = "Да, ще запазим целия заден ред на паркинга." },
                new() { MeetId = meets[0], AuthorId = users["georgi@carmeethub.bg"], Content = "Нося кроасани за всички 🥐" },
                new() { MeetId = meets[1], AuthorId = users["ivan@carmeethub.bg"], Content = "Какво е предвиденото темпо на колоната?" },
                new() { MeetId = meets[1], AuthorId = users["maria@carmeethub.bg"], Content = "Спокойно – без състезания по пътя, спазваме ограниченията." },
                new() { MeetId = meets[2], AuthorId = users["admin@carmeethub.bg"], Content = "Напомняне: проверете спирачната течност преди пистата!" },
            };

            await dbContext.Comments.AddRangeAsync(comments);
        }
    }
}
