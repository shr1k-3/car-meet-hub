using CarMeetHub.Data.Models.Enums;

namespace CarMeetHub.Web.Infrastructure.Extensions
{
    public static class MeetTypeExtensions
    {
        public static string GetIcon(this MeetType type)
            => type switch
            {
                MeetType.CarsAndCoffee => "bi-cup-hot",
                MeetType.Cruise => "bi-signpost-split",
                MeetType.TrackDay => "bi-flag-fill",
                MeetType.Show => "bi-trophy",
                MeetType.Drift => "bi-tornado",
                _ => "bi-car-front",
            };

        public static string GetCssClass(this MeetType type)
            => $"meet-type-{type.ToString().ToLowerInvariant()}";
    }
}
