using BookManagementSystem.Domain.Model;

namespace BookManagementSystem.Domain.DTOs
{
    public class BookDto
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public Guid AuthorId { get; set; }

        public string AuthorName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime PublicationDate { get; set; }
    }
}
