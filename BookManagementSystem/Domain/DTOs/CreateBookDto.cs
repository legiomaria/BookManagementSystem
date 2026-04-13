using BookManagementSystem.Domain.Model;

namespace BookManagementSystem.Domain.DTOs
{
    public class CreateBookDto
    {
        public string Title { get; set; } = string.Empty;

        public Guid AuthorId { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime PublicationDate { get; set; }
    }
}
