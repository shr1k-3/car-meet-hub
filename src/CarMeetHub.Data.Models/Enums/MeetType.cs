using System.ComponentModel.DataAnnotations;

namespace CarMeetHub.Data.Models.Enums
{
    public enum MeetType
    {
        [Display(Name = "Cars & Coffee")]
        CarsAndCoffee = 1,

        [Display(Name = "Круиз")]
        Cruise = 2,

        [Display(Name = "Пистов ден")]
        TrackDay = 3,

        [Display(Name = "Изложение")]
        Show = 4,

        [Display(Name = "Дрифт")]
        Drift = 5,
    }
}
