namespace BookManagementSystem.Domain.Model
{
    public class Book
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public Guid AuthorId { get; set; }

        public Author? Author { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime PublicationDate { get; set; }
    }
}
