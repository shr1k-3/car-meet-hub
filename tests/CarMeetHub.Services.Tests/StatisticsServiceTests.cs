using CarMeetHub.Services.Implementations;
using CarMeetHub.Services.Tests.Infrastructure;

namespace CarMeetHub.Services.Tests
{
    public class StatisticsServiceTests : ServiceTestBase
    {
        [Fact]
        public async Task GetDashboardAsync_ReturnsCorrectCounters()
        {
            var service = new StatisticsService(this.DbContext);

            var result = await service.GetDashboardAsync();

            Assert.Equal(3, result.UsersCount);
            Assert.Equal(3, result.CarsCount);
            Assert.Equal(3, result.UpcomingMeetsCount);
            Assert.Equal(1, result.PastMeetsCount);
            Assert.Equal(1, result.DeletedMeetsCount);
            Assert.Equal(2, result.CommentsCount);
            Assert.Equal(3, result.BrandsCount);
            Assert.Equal(3, result.CitiesCount);
        }

        [Fact]
        public async Task GetDashboardAsync_MeetsPerCity_ExcludesCitiesWithoutMeets()
        {
            var service = new StatisticsService(this.DbContext);

            var result = (await service.GetDashboardAsync()).MeetsPerCity.ToList();

            Assert.Equal(2, result.Count);
            Assert.All(result, x => Assert.Equal(2, x.Value));
            Assert.DoesNotContain(result, x => x.Key == "Русе");
        }
    }
}
