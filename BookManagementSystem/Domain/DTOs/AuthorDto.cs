using BookManagementSystem.Domain.Model;

namespace BookManagementSystem.Domain.DTOs
{
    public class AuthorDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Biography { get; set; } = string.Empty;

       public ICollection<BookDto>? Books { get; set; } 
    }
}
