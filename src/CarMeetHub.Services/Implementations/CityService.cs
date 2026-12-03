using CarMeetHub.Data;
using CarMeetHub.Data.Models;
using CarMeetHub.Services.Contracts;
using CarMeetHub.Services.Exceptions;
using CarMeetHub.Web.ViewModels.Cities;
using CarMeetHub.Web.ViewModels.Common;
using Microsoft.EntityFrameworkCore;

using static CarMeetHub.Common.ErrorMessages;

namespace CarMeetHub.Services.Implementations
{
    public class CityService : ICityService
    {
        private readonly ApplicationDbContext dbContext;

        public CityService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<CityViewModel>> GetAllAsync()
            => await this.dbContext.Cities
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CityViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    MeetsCount = c.Meets.Count,
                })
                .ToListAsync();

        public async Task<IEnumerable<OptionViewModel>> GetOptionsAsync()
            => await this.dbContext.Cities
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new OptionViewModel { Id = c.Id, Name = c.Name })
                .ToListAsync();

        public async Task<CityFormModel?> GetForEditAsync(int id)
            => await this.dbContext.Cities
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CityFormModel { Name = c.Name })
                .FirstOrDefaultAsync();

        public Task<bool> ExistsAsync(int id)
            => this.dbContext.Cities.AnyAsync(c => c.Id == id);

        public async Task<int> CreateAsync(CityFormModel model)
        {
            ArgumentNullException.ThrowIfNull(model);

            var name = model.Name.Trim();
            await this.EnsureNameIsUniqueAsync(name, null);

            var city = new City { Name = name };

            await this.dbContext.Cities.AddAsync(city);
            await this.dbContext.SaveChangesAsync();

            return city.Id;
        }

        public async Task UpdateAsync(int id, CityFormModel model)
        {
            ArgumentNullException.ThrowIfNull(model);

            var city = await this.dbContext.Cities.FindAsync(id)
                ?? throw new EntityNotFoundException(CityNotFound);

            var name = model.Name.Trim();
            await this.EnsureNameIsUniqueAsync(name, id);

            city.Name = name;
            await this.dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var city = await this.dbContext.Cities.FindAsync(id)
                ?? throw new EntityNotFoundException(CityNotFound);

            // Soft-deleted meets still reference the city, so they are counted too
            var hasMeets = await this.dbContext.CarMeets
                .IgnoreQueryFilters()
                .AnyAsync(m => m.CityId == id);

            if (hasMeets)
            {
                throw new BusinessRuleException(CityHasMeets);
            }

            this.dbContext.Cities.Remove(city);
            await this.dbContext.SaveChangesAsync();
        }

        private async Task EnsureNameIsUniqueAsync(string name, int? excludedId)
        {
            var lowerName = name.ToLower();

            var exists = await this.dbContext.Cities
                .AnyAsync(c => c.Name.ToLower() == lowerName && (excludedId == null || c.Id != excludedId));

            if (exists)
            {
                throw new BusinessRuleException(CityExists);
            }
        }
    }
}
