using CarMeetHub.Services.Contracts;
using CarMeetHub.Services.Implementations;

namespace CarMeetHub.Web.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers all business services in the built-in DI container.
        /// Scoped lifetime = one instance per HTTP request (same as the DbContext).
        /// </summary>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<ICityService, CityService>();
            services.AddScoped<ICarService, CarService>();
            services.AddScoped<IMeetService, MeetService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IStatisticsService, StatisticsService>();

            return services;
        }
    }
}
