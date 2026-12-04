namespace CarMeetHub.Web.ViewModels.Common
{
    public class PagedResult<T> : IPagedResult
    {
        public PagedResult(IEnumerable<T> items, int totalCount, int currentPage, int pageSize)
        {
            if (pageSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be positive.");
            }

            this.Items = items.ToList();
            this.TotalCount = totalCount;
            this.CurrentPage = currentPage;
            this.PageSize = pageSize;
        }

        public IReadOnlyCollection<T> Items { get; }

        public int CurrentPage { get; }

        public int PageSize { get; }

        public int TotalCount { get; }

        public int TotalPages => (int)Math.Ceiling(this.TotalCount / (double)this.PageSize);

        public bool HasPreviousPage => this.CurrentPage > 1;

        public bool HasNextPage => this.CurrentPage < this.TotalPages;

        /// <summary>
        /// Clamps a requested page number to a valid value (protects against tampered query strings).
        /// </summary>
        public static int NormalizePage(int requestedPage, int totalCount, int pageSize)
        {
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

            if (requestedPage < 1)
            {
                return 1;
            }

            return requestedPage > totalPages ? totalPages : requestedPage;
        }
    }
}
