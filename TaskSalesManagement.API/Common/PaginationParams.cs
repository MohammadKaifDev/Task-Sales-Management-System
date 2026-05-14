namespace TaskSalesManagement.API.Common
{
    /// <summary>
    /// Pagination parameters accepted by list endpoints via query string.
    /// Example: GET /api/employees?pageNumber=2&pageSize=10
    /// </summary>
    public class PaginationParams
    {
        // Maximum allowed page size - prevents abuse (e.g., ?pageSize=100000)
        private const int MaxPageSize = 100;

        // Default to page 1
        public int PageNumber { get; set; } = 1;

        // Default to 10 items per page, cap at MaxPageSize
        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }
    }

    /// <summary>
    /// Paginated result wrapper - wraps a list with pagination metadata
    /// </summary>
    public class PagedResult<T>
    {
        // The actual list of records for this page
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();

        // Pagination metadata
        public int TotalCount { get; set; }       // Total records in database
        public int PageNumber { get; set; }        // Current page
        public int PageSize { get; set; }          // Records per page
        public int TotalPages { get; set; }        // Total number of pages
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        /// <summary>Factory method to create a PagedResult</summary>
        public static PagedResult<T> Create(IEnumerable<T> items, int totalCount, int pageNumber, int pageSize)
        {
            return new PagedResult<T>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }
    }
}