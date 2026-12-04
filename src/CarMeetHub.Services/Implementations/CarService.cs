using System.Linq.Expressions;
using CarMeetHub.Data;
using CarMeetHub.Data.Models;
using CarMeetHub.Services.Contracts;
using CarMeetHub.Services.Exceptions;
using CarMeetHub.Web.ViewModels.Cars;
using CarMeetHub.Web.ViewModels.Common;
using Microsoft.EntityFrameworkCore;

using static CarMeetHub.Common.ErrorMessages;
using static CarMeetHub.Common.GlobalConstants;

namespace CarMeetHub.Services.Implementations
{
    public class CarService : ICarService
    {
        private static readonly Expression<Func<Car, CarListItemViewModel>> ToListItem = c => new CarListItemViewModel
        {
            Id = c.Id,
            BrandName = c.Brand.Name,
            Model = c.Model,
            Year = c.Year,
            Horsepower = c.Horsepower,
            Color = c.Color,
            ImageUrl = c.ImageUrl,
            OwnerName = c.Owner.Nickname ?? c.Owner.Email!,
        };

        private readonly ApplicationDbContext dbContext;

        public CarService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<PagedResult<CarListItemViewModel>> GetAllAsync(CarFilterModel filter)
        {
            ArgumentNullException.ThrowIfNull(filter);

            IQueryable<Car> query = this.dbContext.Cars.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();

                query = query.Where(c =>
                    c.Model.ToLower().Contains(term) ||
                    c.Brand.Name.ToLower().Contains(term) ||
                    c.Color.ToLower().Contains(term));
            }

            if (filter.BrandId.HasValue)
            {
                query = query.Where(c => c.BrandId == filter.BrandId.Value);
            }

            var totalCount = await query.CountAsync();
            var page = PagedResult<CarListItemViewModel>.NormalizePage(filter.Page, totalCount, CarsPerPage);
            filter.Page = page;

            var items = await query
                .OrderByDescending(c => c.CreatedOn)
                .ThenByDescending(c => c.Id)
                .Skip((page - 1) * CarsPerPage)
                .Take(CarsPerPage)
                .Select(ToListItem)
                .ToListAsync();

            return new PagedResult<CarListItemViewModel>(items, totalCount, page, CarsPerPage);
        }

        public async Task<IEnumerable<CarListItemViewModel>> GetByOwnerAsync(string ownerId)
            => await this.dbContext.Cars
                .AsNoTracking()
                .Where(c => c.OwnerId == ownerId)
                .OrderBy(c => c.Brand.Name)
                .ThenBy(c => c.Model)
                .Select(ToListItem)
                .ToListAsync();

        public async Task<CarDetailsViewModel?> GetDetailsAsync(int id)
            => await this.dbContext.Cars
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CarDetailsViewModel
                {
                    Id = c.Id,
                    BrandName = c.Brand.Name,
                    BrandCountry = c.Brand.Country,
                    Model = c.Model,
                    Year = c.Year,
                    Horsepower = c.Horsepower,
                    Color = c.Color,
                    ImageUrl = c.ImageUrl,
                    Description = c.Description,
                    OwnerId = c.OwnerId,
                    OwnerName = c.Owner.Nickname ?? c.Owner.Email!,
                    CreatedOn = c.CreatedOn,
                })
                .FirstOrDefaultAsync();

        public async Task<CarFormModel> GetForEditAsync(int id, string userId, bool isAdmin)
        {
            var car = await this.GetCarWithPermissionCheckAsync(id, userId, isAdmin);

            return new CarFormModel
            {
                BrandId = car.BrandId,
                Model = car.Model,
                Year = car.Year,
                Horsepower = car.Horsepower,
                Color = car.Color,
                Description = car.Description,
                ImageUrl = car.ImageUrl,
            };
        }

        public async Task<int> CreateAsync(CarFormModel model, string ownerId)
        {
            ArgumentNullException.ThrowIfNull(model);
            await this.ValidateAsync(model);

            var car = new Car { OwnerId = ownerId };
            MapToEntity(model, car);

            await this.dbContext.Cars.AddAsync(car);
            await this.dbContext.SaveChangesAsync();

            return car.Id;
        }

        public async Task UpdateAsync(int id, CarFormModel model, string userId, bool isAdmin)
        {
            ArgumentNullException.ThrowIfNull(model);

            var car = await this.GetCarWithPermissionCheckAsync(id, userId, isAdmin);
            await this.ValidateAsync(model);

            MapToEntity(model, car);
            await this.dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id, string userId, bool isAdmin)
        {
            var car = await this.GetCarWithPermissionCheckAsync(id, userId, isAdmin);

            this.dbContext.Cars.Remove(car);
            await this.dbContext.SaveChangesAsync();
        }

        private static void MapToEntity(CarFormModel model, Car car)
        {
            car.BrandId = model.BrandId!.Value;
            car.Model = model.Model.Trim();
            car.Year = model.Year;
            car.Horsepower = model.Horsepower;
            car.Color = model.Color.Trim();
            car.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
            car.ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim();
        }

        private async Task ValidateAsync(CarFormModel model)
        {
            if (model.BrandId == null || !await this.dbContext.Brands.AnyAsync(b => b.Id == model.BrandId))
            {
                throw new EntityNotFoundException(BrandNotFound);
            }

            if (model.Year > DateTime.UtcNow.Year + 1)
            {
                throw new BusinessRuleException(CarYearInFuture);
            }
        }

        private async Task<Car> GetCarWithPermissionCheckAsync(int id, string userId, bool isAdmin)
        {
            var car = await this.dbContext.Cars.FindAsync(id)
                ?? throw new EntityNotFoundException(CarNotFound);

            if (car.OwnerId != userId && !isAdmin)
            {
                throw new UnauthorizedActionException();
            }

            return car;
        }
    }
}
