namespace CarMeetHub.Web.ViewModels.Admin
{
    public class UserViewModel
    {
        public string Id { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Nickname { get; set; }

        public bool IsAdmin { get; set; }

        public int CarsCount { get; set; }

        public int OrganizedMeetsCount { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
