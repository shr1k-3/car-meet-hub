using CarMeetHub.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

using static CarMeetHub.Common.GlobalConstants;

namespace CarMeetHub.Data.Seeding
{
    public class UsersSeeder : ISeeder
    {
        public const string AdminEmail = "admin@carmeethub.bg";
        public const string AdminPassword = "Admin123!";

        public const string DefaultUserPassword = "User123!";

        public static readonly string[] UserEmails =
        {
            "ivan@carmeethub.bg",
            "maria@carmeethub.bg",
            "georgi@carmeethub.bg",
        };

        private static readonly Dictionary<string, string> Nicknames = new()
        {
            [AdminEmail] = "Admin",
            ["ivan@carmeethub.bg"] = "Ivan_SLK",
            ["maria@carmeethub.bg"] = "MariaDrifts",
            ["georgi@carmeethub.bg"] = "GeoTurbo",
        };

        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await CreateUserAsync(userManager, AdminEmail, AdminPassword, AdministratorRoleName, UserRoleName);

            foreach (var email in UserEmails)
            {
                await CreateUserAsync(userManager, email, DefaultUserPassword, UserRoleName);
            }
        }

        private static async Task CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            params string[] roles)
        {
            if (await userManager.FindByEmailAsync(email) != null)
            {
                return;
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Nickname = Nicknames[email],
            };

            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(Environment.NewLine, result.Errors.Select(e => e.Description)));
            }

            await userManager.AddToRolesAsync(user, roles);
        }
    }
}
