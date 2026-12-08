using CarMeetHub.Services.Exceptions;
using CarMeetHub.Services.Implementations;
using CarMeetHub.Services.Tests.Infrastructure;
using CarMeetHub.Web.ViewModels.Cities;
using Microsoft.EntityFrameworkCore;

namespace CarMeetHub.Services.Tests
{
    public class CityServiceTests : ServiceTestBase
    {
        private readonly CityService service;

        public CityServiceTests()
        {
            this.service = new CityService(this.DbContext);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsCitiesWithActiveMeetsCount()
        {
            var result = (await this.service.GetAllAsync()).ToList();

            Assert.Equal(3, result.Count);

            // The soft-deleted meet in Sofia is not counted
            Assert.Equal(2, result.Single(c => c.Id == this.SofiaId).MeetsCount);
            Assert.Equal(0, result.Single(c => c.Id == this.EmptyCityId).MeetsCount);
        }

        [Fact]
        public async Task GetOptionsAsync_ReturnsAllCities()
        {
            var result = await this.service.GetOptionsAsync();

            Assert.Equal(3, result.Count());
        }

        [Fact]
        public async Task GetForEditAsync_ReturnsModelOrNull()
        {
            var existing = await this.service.GetForEditAsync(this.SofiaId);
            var missing = await this.service.GetForEditAsync(999);

            Assert.Equal("София", existing!.Name);
            Assert.Null(missing);
        }

        [Fact]
        public async Task ExistsAsync_ReturnsCorrectValue()
        {
            Assert.True(await this.service.ExistsAsync(this.VarnaId));
            Assert.False(await this.service.ExistsAsync(999));
        }

        [Fact]
        public async Task CreateAsync_NewCity_AddsIt()
        {
            var id = await this.service.CreateAsync(new CityFormModel { Name = " Пловдив " });

            var city = await this.DbContext.Cities.FindAsync(id);
            Assert.Equal("Пловдив", city!.Name);
        }

        [Fact]
        public async Task CreateAsync_DuplicateName_Throws()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(
                () => this.service.CreateAsync(new CityFormModel { Name = "софия" }));
        }

        [Fact]
        public async Task UpdateAsync_ValidName_Updates()
        {
            await this.service.UpdateAsync(this.EmptyCityId, new CityFormModel { Name = "Русе (център)" });

            var city = await this.DbContext.Cities.FindAsync(this.EmptyCityId);
            Assert.Equal("Русе (център)", city!.Name);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateName_Throws()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(
                () => this.service.UpdateAsync(this.EmptyCityId, new CityFormModel { Name = "Варна" }));
        }

        [Fact]
        public async Task UpdateAsync_MissingCity_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.service.UpdateAsync(999, new CityFormModel { Name = "Нов" }));
        }

        [Fact]
        public async Task DeleteAsync_CityWithoutMeets_RemovesIt()
        {
            await this.service.DeleteAsync(this.EmptyCityId);

            Assert.False(await this.DbContext.Cities.AnyAsync(c => c.Id == this.EmptyCityId));
        }

        [Fact]
        public async Task DeleteAsync_CityWithMeets_Throws()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(() => this.service.DeleteAsync(this.SofiaId));
        }

        [Fact]
        public async Task DeleteAsync_MissingCity_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(() => this.service.DeleteAsync(999));
        }
    }
}
