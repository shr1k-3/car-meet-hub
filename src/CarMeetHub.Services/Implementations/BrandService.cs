using CarMeetHub.Data;
using CarMeetHub.Data.Models;
using CarMeetHub.Services.Contracts;
using CarMeetHub.Services.Exceptions;
using CarMeetHub.Web.ViewModels.Brands;
using CarMeetHub.Web.ViewModels.Common;
using Microsoft.EntityFrameworkCore;

using static CarMeetHub.Common.ErrorMessages;

namespace CarMeetHub.Services.Implementations
{
    public class BrandService : IBrandService
    {
        private readonly ApplicationDbContext dbContext;

        public BrandService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<BrandViewModel>> GetAllAsync()
            => await this.dbContext.Brands
                .AsNoTracking()
                .OrderBy(b => b.Name)
                .Select(b => new BrandViewModel
                {
                    Id = b.Id,
                    Name = b.Name,
                    Country = b.Country,
                    CarsCount = b.Cars.Count,
                })
                .ToListAsync();

        public async Task<IEnumerable<OptionViewModel>> GetOptionsAsync()
            => await this.dbContext.Brands
                .AsNoTracking()
                .OrderBy(b => b.Name)
                .Select(b => new OptionViewModel { Id = b.Id, Name = b.Name })
                .ToListAsync();

        public async Task<BrandFormModel?> GetForEditAsync(int id)
            => await this.dbContext.Brands
                .AsNoTracking()
                .Where(b => b.Id == id)
                .Select(b => new BrandFormModel { Name = b.Name, Country = b.Country })
                .FirstOrDefaultAsync();

        public Task<bool> ExistsAsync(int id)
            => this.dbContext.Brands.AnyAsync(b => b.Id == id);

        public async Task<int> CreateAsync(BrandFormModel model)
        {
            ArgumentNullException.ThrowIfNull(model);

            var name = model.Name.Trim();
            await this.EnsureNameIsUniqueAsync(name, null);

            var brand = new Brand
            {
                Name = name,
                Country = model.Country.Trim(),
            };

            await this.dbContext.Brands.AddAsync(brand);
            await this.dbContext.SaveChangesAsync();

            return brand.Id;
        }

        public async Task UpdateAsync(int id, BrandFormModel model)
        {
            ArgumentNullException.ThrowIfNull(model);

            var brand = await this.dbContext.Brands.FindAsync(id)
                ?? throw new EntityNotFoundException(BrandNotFound);

            var name = model.Name.Trim();
            await this.EnsureNameIsUniqueAsync(name, id);

            brand.Name = name;
            brand.Country = model.Country.Trim();

            await this.dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var brand = await this.dbContext.Brands.FindAsync(id)
                ?? throw new EntityNotFoundException(BrandNotFound);

            if (await this.dbContext.Cars.AnyAsync(c => c.BrandId == id))
            {
                throw new BusinessRuleException(BrandHasCars);
            }

            this.dbContext.Brands.Remove(brand);
            await this.dbContext.SaveChangesAsync();
        }

        private async Task EnsureNameIsUniqueAsync(string name, int? excludedId)
        {
            var lowerName = name.ToLower();

            var exists = await this.dbContext.Brands
                .AnyAsync(b => b.Name.ToLower() == lowerName && (excludedId == null || b.Id != excludedId));

            if (exists)
            {
                throw new BusinessRuleException(BrandExists);
            }
        }
    }
}
