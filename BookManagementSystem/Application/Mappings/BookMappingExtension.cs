using BookManagementSystem.Domain.DTOs;
using BookManagementSystem.Domain.Model;

namespace BookManagementSystem.Application.Mappings
{
    public static class BookMappingExtension
    {

        public static BookDto ToDto(this Book book)
        {
            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                AuthorName = book.Author != null ? book.Author.Name : string.Empty,
                AuthorId = book.AuthorId,
                Description = book.Description,
                PublicationDate = book.PublicationDate
            };
        }

        public static Book ToEntity(this CreateBookDto dto)
        {
            return new Book
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                AuthorId = dto.AuthorId,
                Description = dto.Description,
                PublicationDate = dto.PublicationDate
            };
        }

        public static void UpdateFromDto(this Book book, UpdateBookDto dto)
        {
            book.Title = dto.Title;
            book.Description = dto.Description;
            book.AuthorId = dto.AuthorId;
            book.PublicationDate = dto.PublicationDate; 
            
        }
    }
}
