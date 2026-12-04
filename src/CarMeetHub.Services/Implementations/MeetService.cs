using System.Linq.Expressions;
using CarMeetHub.Data;
using CarMeetHub.Data.Models;
using CarMeetHub.Services.Contracts;
using CarMeetHub.Services.Exceptions;
using CarMeetHub.Web.ViewModels.Admin;
using CarMeetHub.Web.ViewModels.Common;
using CarMeetHub.Web.ViewModels.Meets;
using Microsoft.EntityFrameworkCore;

using static CarMeetHub.Common.ErrorMessages;
using static CarMeetHub.Common.GlobalConstants;

namespace CarMeetHub.Services.Implementations
{
    public class MeetService : IMeetService
    {
        private static readonly Expression<Func<CarMeet, MeetListItemViewModel>> ToListItem = m => new MeetListItemViewModel
        {
            Id = m.Id,
            Title = m.Title,
            StartsOn = m.StartsOn,
            CityName = m.City.Name,
            Type = m.Type,
            AttendeesCount = m.Attendances.Count,
            MaxAttendees = m.MaxAttendees,
            OrganizerName = m.Organizer.Nickname ?? m.Organizer.Email!,
        };

        private readonly ApplicationDbContext dbContext;

        public MeetService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<PagedResult<MeetListItemViewModel>> GetAllAsync(MeetFilterModel filter)
        {
            ArgumentNullException.ThrowIfNull(filter);

            IQueryable<CarMeet> query = this.dbContext.CarMeets.AsNoTracking();

            if (!filter.IncludePast)
            {
                var now = DateTime.Now;
                query = query.Where(m => m.StartsOn >= now);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();

                query = query.Where(m =>
                    m.Title.ToLower().Contains(term) ||
                    m.Description.ToLower().Contains(term) ||
                    m.Address.ToLower().Contains(term));
            }

            if (filter.CityId.HasValue)
            {
                query = query.Where(m => m.CityId == filter.CityId.Value);
            }

            if (filter.Type.HasValue)
            {
                query = query.Where(m => m.Type == filter.Type.Value);
            }

            query = filter.Sorting switch
            {
                MeetSorting.Newest => query.OrderByDescending(m => m.CreatedOn).ThenByDescending(m => m.Id),
                MeetSorting.MostPopular => query.OrderByDescending(m => m.Attendances.Count).ThenBy(m => m.StartsOn),
                _ => query.OrderBy(m => m.StartsOn).ThenBy(m => m.Id),
            };

            var totalCount = await query.CountAsync();
            var page = PagedResult<MeetListItemViewModel>.NormalizePage(filter.Page, totalCount, MeetsPerPage);
            filter.Page = page;

            var items = await query
                .Skip((page - 1) * MeetsPerPage)
                .Take(MeetsPerPage)
                .Select(ToListItem)
                .ToListAsync();

            return new PagedResult<MeetListItemViewModel>(items, totalCount, page, MeetsPerPage);
        }

        public async Task<IEnumerable<MeetListItemViewModel>> GetUpcomingAsync(int count)
        {
            if (count <= 0)
            {
                return new List<MeetListItemViewModel>();
            }

            var now = DateTime.Now;

            return await this.dbContext.CarMeets
                .AsNoTracking()
                .Where(m => m.StartsOn >= now)
                .OrderBy(m => m.StartsOn)
                .Take(count)
                .Select(ToListItem)
                .ToListAsync();
        }

        public async Task<MeetDetailsViewModel?> GetDetailsAsync(int id, string? currentUserId)
            => await this.dbContext.CarMeets
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new MeetDetailsViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    Description = m.Description,
                    Address = m.Address,
                    StartsOn = m.StartsOn,
                    CityName = m.City.Name,
                    Type = m.Type,
                    MaxAttendees = m.MaxAttendees,
                    AttendeesCount = m.Attendances.Count,
                    OrganizerId = m.OrganizerId,
                    OrganizerName = m.Organizer.Nickname ?? m.Organizer.Email!,
                    IsCurrentUserOrganizer = currentUserId != null && m.OrganizerId == currentUserId,
                    IsCurrentUserAttending = currentUserId != null && m.Attendances.Any(a => a.UserId == currentUserId),
                    AttendeeNames = m.Attendances
                        .OrderBy(a => a.JoinedOn)
                        .Select(a => a.User.Nickname ?? a.User.Email!)
                        .ToList(),
                })
                .FirstOrDefaultAsync();

        public async Task<MyMeetsViewModel> GetMyMeetsAsync(string userId)
        {
            var organized = await this.dbContext.CarMeets
                .AsNoTracking()
                .Where(m => m.OrganizerId == userId)
                .OrderByDescending(m => m.StartsOn)
                .Select(ToListItem)
                .ToListAsync();

            var attending = await this.dbContext.CarMeets
                .AsNoTracking()
                .Where(m => m.Attendances.Any(a => a.UserId == userId))
                .OrderByDescending(m => m.StartsOn)
                .Select(ToListItem)
                .ToListAsync();

            return new MyMeetsViewModel
            {
                Organized = organized,
                Attending = attending,
            };
        }

        public async Task<MeetFormModel> GetForEditAsync(int id, string userId, bool isAdmin)
        {
            var meet = await this.GetMeetWithPermissionCheckAsync(id, userId, isAdmin);

            return new MeetFormModel
            {
                Title = meet.Title,
                Description = meet.Description,
                Address = meet.Address,
                StartsOn = meet.StartsOn,
                Type = meet.Type,
                MaxAttendees = meet.MaxAttendees,
                CityId = meet.CityId,
            };
        }

        public async Task<int> CreateAsync(MeetFormModel model, string organizerId)
        {
            ArgumentNullException.ThrowIfNull(model);
            await this.ValidateAsync(model);

            var meet = new CarMeet { OrganizerId = organizerId };
            MapToEntity(model, meet);

            await this.dbContext.CarMeets.AddAsync(meet);
            await this.dbContext.SaveChangesAsync();

            return meet.Id;
        }

        public async Task UpdateAsync(int id, MeetFormModel model, string userId, bool isAdmin)
        {
            ArgumentNullException.ThrowIfNull(model);

            var meet = await this.GetMeetWithPermissionCheckAsync(id, userId, isAdmin);
            await this.ValidateAsync(model);

            var attendeesCount = await this.dbContext.MeetAttendances.CountAsync(a => a.MeetId == id);
            if (model.MaxAttendees < attendeesCount)
            {
                throw new BusinessRuleException(MaxAttendeesTooLow);
            }

            MapToEntity(model, meet);
            await this.dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id, string userId, bool isAdmin)
        {
            var meet = await this.GetMeetWithPermissionCheckAsync(id, userId, isAdmin);

            meet.IsDeleted = true;
            meet.DeletedOn = DateTime.UtcNow;

            await this.dbContext.SaveChangesAsync();
        }

        public async Task JoinAsync(int meetId, string userId)
        {
            var meet = await this.dbContext.CarMeets
                .Where(m => m.Id == meetId)
                .Select(m => new
                {
                    m.OrganizerId,
                    m.StartsOn,
                    m.MaxAttendees,
                    AttendeesCount = m.Attendances.Count,
                    AlreadyJoined = m.Attendances.Any(a => a.UserId == userId),
                })
                .FirstOrDefaultAsync()
                ?? throw new EntityNotFoundException(MeetNotFound);

            if (meet.StartsOn < DateTime.Now)
            {
                throw new BusinessRuleException(MeetInPast);
            }

            if (meet.OrganizerId == userId)
            {
                throw new BusinessRuleException(OrganizerCannotJoin);
            }

            if (meet.AlreadyJoined)
            {
                throw new BusinessRuleException(MeetAlreadyJoined);
            }

            if (meet.AttendeesCount >= meet.MaxAttendees)
            {
                throw new BusinessRuleException(MeetIsFull);
            }

            await this.dbContext.MeetAttendances.AddAsync(new MeetAttendance
            {
                MeetId = meetId,
                UserId = userId,
            });

            await this.dbContext.SaveChangesAsync();
        }

        public async Task LeaveAsync(int meetId, string userId)
        {
            if (!await this.dbContext.CarMeets.AnyAsync(m => m.Id == meetId))
            {
                throw new EntityNotFoundException(MeetNotFound);
            }

            var attendance = await this.dbContext.MeetAttendances
                .FirstOrDefaultAsync(a => a.MeetId == meetId && a.UserId == userId)
                ?? throw new BusinessRuleException(MeetNotJoined);

            this.dbContext.MeetAttendances.Remove(attendance);
            await this.dbContext.SaveChangesAsync();
        }

        public async Task<PagedResult<AdminMeetViewModel>> GetAllForAdminAsync(int page)
        {
            var query = this.dbContext.CarMeets
                .IgnoreQueryFilters()
                .AsNoTracking();

            var totalCount = await query.CountAsync();
            page = PagedResult<AdminMeetViewModel>.NormalizePage(page, totalCount, AdminItemsPerPage);

            var items = await query
                .OrderByDescending(m => m.StartsOn)
                .ThenByDescending(m => m.Id)
                .Skip((page - 1) * AdminItemsPerPage)
                .Take(AdminItemsPerPage)
                .Select(m => new AdminMeetViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    StartsOn = m.StartsOn,
                    CityName = m.City.Name,
                    Type = m.Type,
                    MaxAttendees = m.MaxAttendees,
                    AttendeesCount = m.Attendances.Count,
                    OrganizerName = m.Organizer.Nickname ?? m.Organizer.Email!,
                    IsDeleted = m.IsDeleted,
                    CommentsCount = m.Comments.Count(c => !c.IsDeleted),
                })
                .ToListAsync();

            return new PagedResult<AdminMeetViewModel>(items, totalCount, page, AdminItemsPerPage);
        }

        public async Task RestoreAsync(int id)
        {
            var meet = await this.dbContext.CarMeets
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(m => m.Id == id)
                ?? throw new EntityNotFoundException(MeetNotFound);

            meet.IsDeleted = false;
            meet.DeletedOn = null;

            await this.dbContext.SaveChangesAsync();
        }

        private static void MapToEntity(MeetFormModel model, CarMeet meet)
        {
            meet.Title = model.Title.Trim();
            meet.Description = model.Description.Trim();
            meet.Address = model.Address.Trim();
            meet.StartsOn = model.StartsOn!.Value;
            meet.Type = model.Type!.Value;
            meet.MaxAttendees = model.MaxAttendees;
            meet.CityId = model.CityId!.Value;
        }

        private async Task ValidateAsync(MeetFormModel model)
        {
            if (model.CityId == null || !await this.dbContext.Cities.AnyAsync(c => c.Id == model.CityId))
            {
                throw new EntityNotFoundException(CityNotFound);
            }

            if (model.StartsOn == null || model.StartsOn <= DateTime.Now)
            {
                throw new BusinessRuleException(FutureDate);
            }

            if (model.Type == null || !Enum.IsDefined(model.Type.Value))
            {
                throw new BusinessRuleException(RequiredField.Replace("{0}", "Тип"));
            }
        }

        private async Task<CarMeet> GetMeetWithPermissionCheckAsync(int id, string userId, bool isAdmin)
        {
            var meet = await this.dbContext.CarMeets.FirstOrDefaultAsync(m => m.Id == id)
                ?? throw new EntityNotFoundException(MeetNotFound);

            if (meet.OrganizerId != userId && !isAdmin)
            {
                throw new UnauthorizedActionException();
            }

            return meet;
        }
    }
}
