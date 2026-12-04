namespace CarMeetHub.Web.ViewModels.Common
{
    /// <summary>
    /// A simple Id/Name pair used to fill drop-down lists.
    /// </summary>
    public class OptionViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
    }
}
