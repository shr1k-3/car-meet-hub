namespace CarMeetHub.Web.ViewModels.Admin
{
    public class DashboardViewModel
    {
        public int UsersCount { get; set; }

        public int CarsCount { get; set; }

        public int UpcomingMeetsCount { get; set; }

        public int PastMeetsCount { get; set; }

        public int DeletedMeetsCount { get; set; }

        public int CommentsCount { get; set; }

        public int BrandsCount { get; set; }

        public int CitiesCount { get; set; }

        public IEnumerable<KeyValuePair<string, int>> MeetsPerCity { get; set; } = new List<KeyValuePair<string, int>>();
    }
}
