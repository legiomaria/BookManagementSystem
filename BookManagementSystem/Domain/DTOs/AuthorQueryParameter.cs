namespace BookManagementSystem.Domain.DTOs
{
    public class AuthorQueryParameter
    {
        public string SearchTerm { get; set; } = string.Empty;

        public string SortBy { get; set; } = "Name";

        public bool SortDescending { get; set; } = false;

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
