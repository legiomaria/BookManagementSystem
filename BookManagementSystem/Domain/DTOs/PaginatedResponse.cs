namespace BookManagementSystem.Domain.DTOs
{
    public class PaginatedResponse<T>
    {
        public IEnumerable<T> Items { get; set; } = [];

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }

        public bool HasPreviousPages => PageNumber > 1;

        public bool HasNextPages => PageNumber < TotalPages;
    }
}
