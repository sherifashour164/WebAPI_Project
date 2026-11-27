namespace WebAPI_Project.Results
{
    /// <summary>
    /// One page of records plus the metadata a client needs to page through the rest.
    /// </summary>
    /// <typeparam name="T">The type of the records in the page.</typeparam>
    public class PaginatedList<T>
    {
        /// <summary>The largest page a client may request.</summary>
        private const int MaxPageSize = 20;

        private int _pageSize = 10;

        /// <summary>Gets or sets the one-based number of this page.</summary>
        public int PageNumber { get; set; } = 1;

        /// <summary>Gets or sets the total number of records across every page.</summary>
        public int TotalRecords { get; set; }

        /// <summary>Gets or sets the total number of pages.</summary>
        public int TotalPage { get; set; }

        /// <summary>
        /// Gets or sets the requested page size. Any value above <see cref="MaxPageSize"/> is clamped down to it.
        /// </summary>
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }

        /// <summary>Gets or sets the records in this page.</summary>
        public IEnumerable<T>? Data { get; set; }
    }
}
