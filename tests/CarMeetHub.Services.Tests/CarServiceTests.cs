using CarMeetHub.Services.Exceptions;
using CarMeetHub.Services.Implementations;
using CarMeetHub.Services.Tests.Infrastructure;
using CarMeetHub.Web.ViewModels.Cars;
using Microsoft.EntityFrameworkCore;

namespace CarMeetHub.Services.Tests
{
    public class CarServiceTests : ServiceTestBase
    {
        private readonly CarService service;

        public CarServiceTests()
        {
            this.service = new CarService(this.DbContext);
        }

        [Fact]
        public async Task GetAllAsync_NoFilter_ReturnsAllCarsNewestFirst()
        {
            var result = await this.service.GetAllAsync(new CarFilterModel());

            Assert.Equal(3, result.TotalCount);
            Assert.Equal("330i", result.Items.First().Model);
            Assert.Equal(1, result.CurrentPage);
        }

        [Theory]
        [InlineData("m3", 1)]
        [InlineData("MERCEDES", 1)]
        [InlineData("син", 1)]
        [InlineData("няма-такава", 0)]
        public async Task GetAllAsync_SearchTerm_FiltersByModelBrandOrColor(string term, int expectedCount)
        {
            var result = await this.service.GetAllAsync(new CarFilterModel { SearchTerm = term });

            Assert.Equal(expectedCount, result.TotalCount);
        }

        [Fact]
        public async Task GetAllAsync_BrandFilter_ReturnsOnlyThatBrand()
        {
            var result = await this.service.GetAllAsync(new CarFilterModel { BrandId = this.BmwId });

            Assert.Equal(2, result.TotalCount);
            Assert.All(result.Items, c => Assert.Equal("BMW", c.BrandName));
        }

        [Fact]
        public async Task GetAllAsync_TamperedPage_IsNormalized()
        {
            var filter = new CarFilterModel { Page = 500 };

            var result = await this.service.GetAllAsync(filter);

            Assert.Equal(1, result.CurrentPage);
            Assert.Equal(1, filter.Page);
            Assert.NotEmpty(result.Items);
        }

        [Fact]
        public async Task GetByOwnerAsync_ReturnsOnlyOwnersCars()
        {
            var result = (await this.service.GetByOwnerAsync(OtherUserId)).ToList();

            Assert.Equal(2, result.Count);

            // Users without nickname are displayed by e-mail
            Assert.All(result, c => Assert.Equal("other@test.bg", c.OwnerName));
        }

        [Fact]
        public async Task GetDetailsAsync_ExistingCar_ReturnsDetails()
        {
            var result = await this.service.GetDetailsAsync(this.OwnerCarId);

            Assert.NotNull(result);
            Assert.Equal("Mercedes-Benz SLK 230", result!.FullName);
            Assert.Equal("Owner", result.OwnerName);
            Assert.Equal(OwnerId, result.OwnerId);
            Assert.Equal("Германия", result.BrandCountry);
        }

        [Fact]
        public async Task GetDetailsAsync_MissingCar_ReturnsNull()
        {
            Assert.Null(await this.service.GetDetailsAsync(999));
        }

        [Fact]
        public async Task CreateAsync_ValidModel_CreatesCarForOwner()
        {
            var model = CreateValidModel(this.BmwId);

            var id = await this.service.CreateAsync(model, OwnerId);

            var car = await this.DbContext.Cars.FindAsync(id);
            Assert.NotNull(car);
            Assert.Equal(OwnerId, car!.OwnerId);
            Assert.Equal("Z4", car.Model);
            Assert.Null(car.ImageUrl);
        }

        [Fact]
        public async Task CreateAsync_MissingBrand_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.service.CreateAsync(CreateValidModel(999), OwnerId));
        }

        [Fact]
        public async Task CreateAsync_YearInFuture_Throws()
        {
            var model = CreateValidModel(this.BmwId);
            model.Year = DateTime.UtcNow.Year + 5;

            await Assert.ThrowsAsync<BusinessRuleException>(() => this.service.CreateAsync(model, OwnerId));
        }

        [Fact]
        public async Task GetForEditAsync_Owner_ReturnsModel()
        {
            var result = await this.service.GetForEditAsync(this.OwnerCarId, OwnerId, isAdmin: false);

            Assert.Equal("SLK 230", result.Model);
            Assert.Equal(this.MercedesId, result.BrandId);
        }

        [Fact]
        public async Task GetForEditAsync_AdminWhoIsNotOwner_ReturnsModel()
        {
            var result = await this.service.GetForEditAsync(this.OwnerCarId, AdminId, isAdmin: true);

            Assert.Equal(2001, result.Year);
        }

        [Fact]
        public async Task GetForEditAsync_OtherUser_Throws()
        {
            await Assert.ThrowsAsync<UnauthorizedActionException>(
                () => this.service.GetForEditAsync(this.OwnerCarId, OtherUserId, isAdmin: false));
        }

        [Fact]
        public async Task GetForEditAsync_MissingCar_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.service.GetForEditAsync(999, OwnerId, isAdmin: false));
        }

        [Fact]
        public async Task UpdateAsync_Owner_UpdatesCar()
        {
            var model = CreateValidModel(this.MercedesId);
            model.Model = "SLK 32 AMG";
            model.ImageUrl = "https://example.com/slk.jpg";

            await this.service.UpdateAsync(this.OwnerCarId, model, OwnerId, isAdmin: false);

            var car = await this.DbContext.Cars.FindAsync(this.OwnerCarId);
            Assert.Equal("SLK 32 AMG", car!.Model);
            Assert.Equal("https://example.com/slk.jpg", car.ImageUrl);
        }

        [Fact]
        public async Task UpdateAsync_OtherUser_Throws()
        {
            await Assert.ThrowsAsync<UnauthorizedActionException>(
                () => this.service.UpdateAsync(this.OwnerCarId, CreateValidModel(this.BmwId), OtherUserId, isAdmin: false));
        }

        [Fact]
        public async Task DeleteAsync_Owner_RemovesCar()
        {
            await this.service.DeleteAsync(this.OwnerCarId, OwnerId, isAdmin: false);

            Assert.False(await this.DbContext.Cars.AnyAsync(c => c.Id == this.OwnerCarId));
        }

        [Fact]
        public async Task DeleteAsync_Admin_RemovesCar()
        {
            await this.service.DeleteAsync(this.OwnerCarId, AdminId, isAdmin: true);

            Assert.Equal(2, await this.DbContext.Cars.CountAsync());
        }

        [Fact]
        public async Task DeleteAsync_OtherUser_Throws()
        {
            await Assert.ThrowsAsync<UnauthorizedActionException>(
                () => this.service.DeleteAsync(this.OwnerCarId, OtherUserId, isAdmin: false));
        }

        private static CarFormModel CreateValidModel(int brandId)
            => new()
            {
                BrandId = brandId,
                Model = " Z4 ",
                Year = 2019,
                Horsepower = 340,
                Color = "Червен",
                Description = "  ",
                ImageUrl = null,
            };
    }
}
