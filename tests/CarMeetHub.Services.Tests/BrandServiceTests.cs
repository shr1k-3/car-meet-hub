using CarMeetHub.Services.Exceptions;
using CarMeetHub.Services.Implementations;
using CarMeetHub.Services.Tests.Infrastructure;
using CarMeetHub.Web.ViewModels.Brands;
using Microsoft.EntityFrameworkCore;

namespace CarMeetHub.Services.Tests
{
    public class BrandServiceTests : ServiceTestBase
    {
        private readonly BrandService service;

        public BrandServiceTests()
        {
            this.service = new BrandService(this.DbContext);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllBrandsOrderedByNameWithCarsCount()
        {
            var result = (await this.service.GetAllAsync()).ToList();

            Assert.Equal(3, result.Count);
            Assert.Equal(new[] { "BMW", "Lada", "Mercedes-Benz" }, result.Select(b => b.Name));
            Assert.Equal(2, result.Single(b => b.Name == "BMW").CarsCount);
            Assert.Equal(0, result.Single(b => b.Name == "Lada").CarsCount);
        }

        [Fact]
        public async Task GetOptionsAsync_ReturnsIdAndName()
        {
            var result = (await this.service.GetOptionsAsync()).ToList();

            Assert.Equal(3, result.Count);
            Assert.Contains(result, o => o.Id == this.BmwId && o.Name == "BMW");
        }

        [Fact]
        public async Task GetForEditAsync_ExistingBrand_ReturnsFormModel()
        {
            var result = await this.service.GetForEditAsync(this.BmwId);

            Assert.NotNull(result);
            Assert.Equal("BMW", result!.Name);
            Assert.Equal("Германия", result.Country);
        }

        [Fact]
        public async Task GetForEditAsync_MissingBrand_ReturnsNull()
        {
            Assert.Null(await this.service.GetForEditAsync(999));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ExistsAsync_ReturnsCorrectValue(bool shouldExist)
        {
            var id = shouldExist ? this.BmwId : 999;

            Assert.Equal(shouldExist, await this.service.ExistsAsync(id));
        }

        [Fact]
        public async Task CreateAsync_ValidModel_AddsTrimmedBrand()
        {
            var id = await this.service.CreateAsync(new BrandFormModel { Name = "  Toyota  ", Country = " Япония " });

            var brand = await this.DbContext.Brands.FindAsync(id);
            Assert.NotNull(brand);
            Assert.Equal("Toyota", brand!.Name);
            Assert.Equal("Япония", brand.Country);
        }

        [Fact]
        public async Task CreateAsync_DuplicateNameIgnoringCase_Throws()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(
                () => this.service.CreateAsync(new BrandFormModel { Name = "bmw", Country = "Германия" }));

            Assert.Equal(3, await this.DbContext.Brands.CountAsync());
        }

        [Fact]
        public async Task CreateAsync_NullModel_Throws()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => this.service.CreateAsync(null!));
        }

        [Fact]
        public async Task UpdateAsync_ValidModel_UpdatesBrand()
        {
            await this.service.UpdateAsync(this.BmwId, new BrandFormModel { Name = "BMW M", Country = "Германия" });

            var brand = await this.DbContext.Brands.FindAsync(this.BmwId);
            Assert.Equal("BMW M", brand!.Name);
            Assert.NotNull(brand.ModifiedOn);
        }

        [Fact]
        public async Task UpdateAsync_SameNameForSameBrand_DoesNotThrow()
        {
            await this.service.UpdateAsync(this.BmwId, new BrandFormModel { Name = "BMW", Country = "Bavaria" });

            var brand = await this.DbContext.Brands.FindAsync(this.BmwId);
            Assert.Equal("Bavaria", brand!.Country);
        }

        [Fact]
        public async Task UpdateAsync_NameOfAnotherBrand_Throws()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(
                () => this.service.UpdateAsync(this.BmwId, new BrandFormModel { Name = "Lada", Country = "X" }));
        }

        [Fact]
        public async Task UpdateAsync_MissingBrand_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.service.UpdateAsync(999, new BrandFormModel { Name = "X", Country = "Y" }));
        }

        [Fact]
        public async Task DeleteAsync_BrandWithoutCars_RemovesIt()
        {
            await this.service.DeleteAsync(this.EmptyBrandId);

            Assert.False(await this.DbContext.Brands.AnyAsync(b => b.Id == this.EmptyBrandId));
        }

        [Fact]
        public async Task DeleteAsync_BrandWithCars_Throws()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(() => this.service.DeleteAsync(this.BmwId));
        }

        [Fact]
        public async Task DeleteAsync_MissingBrand_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(() => this.service.DeleteAsync(999));
        }
    }
}
