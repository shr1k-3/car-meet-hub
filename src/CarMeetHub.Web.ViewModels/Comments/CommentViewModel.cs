namespace CarMeetHub.Web.ViewModels.Comments
{
    /// <summary>
    /// Returned as JSON by the comments API. Content is plain text and is
    /// inserted in the page with textContent (never innerHTML) to prevent XSS.
    /// </summary>
    public class CommentViewModel
    {
        public int Id { get; set; }

        public string Content { get; set; } = null!;

        public string AuthorName { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public bool CanDelete { get; set; }
    }
}
