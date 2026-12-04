namespace CarMeetHub.Web.ViewModels.Common
{
    /// <summary>
    /// Non-generic view of a paged result, so that a single pagination partial
    /// can render paging for any kind of list.
    /// </summary>
    public interface IPagedResult
    {
        int CurrentPage { get; }

        int TotalPages { get; }

        int TotalCount { get; }

        bool HasPreviousPage { get; }

        bool HasNextPage { get; }
    }
}
