namespace BookManagementSystem.Domain.DTOs
{
    public class BookQueryParameter
    {
        public string SearchTerm { get; set; } = string.Empty;

        public Guid? AuthorId { get; set; }

        public DateTime? PublishedFrom { get; set; }

        public DateTime? PublishedTo { get; set; }

        public string sortBy { get; set; } = "Title";

        public bool SortDescending { get; set; } = false;

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
