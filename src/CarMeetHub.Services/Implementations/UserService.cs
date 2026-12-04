using CarMeetHub.Data;
using CarMeetHub.Data.Models;
using CarMeetHub.Services.Contracts;
using CarMeetHub.Services.Exceptions;
using CarMeetHub.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using static CarMeetHub.Common.ErrorMessages;
using static CarMeetHub.Common.GlobalConstants;

namespace CarMeetHub.Services.Implementations
{
    public class UserService : IUserService
    {
        public const string CannotRemoveOwnAdminRole = "Не можете да премахнете собствените си администраторски права.";

        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;

        public UserService(ApplicationDbContext dbContext, UserManager<ApplicationUser> userManager)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
        }

        public async Task<IEnumerable<UserViewModel>> GetAllAsync(string? searchTerm)
        {
            var adminRoleId = await this.dbContext.Roles
                .Where(r => r.Name == AdministratorRoleName)
                .Select(r => r.Id)
                .FirstOrDefaultAsync();

            var query = this.dbContext.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();

                query = query.Where(u =>
                    u.Email!.ToLower().Contains(term) ||
                    (u.Nickname != null && u.Nickname.ToLower().Contains(term)));
            }

            return await query
                .OrderBy(u => u.Email)
                .Select(u => new UserViewModel
                {
                    Id = u.Id,
                    Email = u.Email!,
                    Nickname = u.Nickname,
                    CreatedOn = u.CreatedOn,
                    CarsCount = u.Cars.Count,
                    OrganizedMeetsCount = u.OrganizedMeets.Count,
                    IsAdmin = adminRoleId != null &&
                              this.dbContext.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == adminRoleId),
                })
                .ToListAsync();
        }

        public async Task SetAdministratorAsync(string userId, bool makeAdministrator, string currentUserId)
        {
            if (!makeAdministrator && userId == currentUserId)
            {
                throw new BusinessRuleException(CannotRemoveOwnAdminRole);
            }

            var user = await this.userManager.FindByIdAsync(userId)
                ?? throw new EntityNotFoundException(UserNotFound);

            var isAdmin = await this.userManager.IsInRoleAsync(user, AdministratorRoleName);

            IdentityResult? result = null;

            if (makeAdministrator && !isAdmin)
            {
                result = await this.userManager.AddToRoleAsync(user, AdministratorRoleName);
            }
            else if (!makeAdministrator && isAdmin)
            {
                result = await this.userManager.RemoveFromRoleAsync(user, AdministratorRoleName);
            }

            if (result is { Succeeded: false })
            {
                throw new BusinessRuleException(string.Join(" ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
