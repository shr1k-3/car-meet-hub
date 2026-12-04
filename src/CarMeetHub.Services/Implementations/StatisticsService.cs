using CarMeetHub.Data;
using CarMeetHub.Services.Contracts;
using CarMeetHub.Web.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace CarMeetHub.Services.Implementations
{
    public class StatisticsService : IStatisticsService
    {
        private readonly ApplicationDbContext dbContext;

        public StatisticsService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<DashboardViewModel> GetDashboardAsync()
        {
            var now = DateTime.Now;

            var meetsPerCity = await this.dbContext.Cities
                .AsNoTracking()
                .Select(c => new { c.Name, Count = c.Meets.Count })
                .Where(x => x.Count > 0)
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.Name)
                .Take(5)
                .ToListAsync();

            return new DashboardViewModel
            {
                UsersCount = await this.dbContext.Users.CountAsync(),
                CarsCount = await this.dbContext.Cars.CountAsync(),
                UpcomingMeetsCount = await this.dbContext.CarMeets.CountAsync(m => m.StartsOn >= now),
                PastMeetsCount = await this.dbContext.CarMeets.CountAsync(m => m.StartsOn < now),
                DeletedMeetsCount = await this.dbContext.CarMeets.IgnoreQueryFilters().CountAsync(m => m.IsDeleted),
                CommentsCount = await this.dbContext.Comments.CountAsync(),
                BrandsCount = await this.dbContext.Brands.CountAsync(),
                CitiesCount = await this.dbContext.Cities.CountAsync(),
                MeetsPerCity = meetsPerCity
                    .Select(x => new KeyValuePair<string, int>(x.Name, x.Count))
                    .ToList(),
            };
        }
    }
}
