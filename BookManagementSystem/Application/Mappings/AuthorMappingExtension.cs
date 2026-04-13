using BookManagementSystem.Domain.DTOs;
using BookManagementSystem.Domain.Model;

namespace BookManagementSystem.Application.Mappings
{
    public static class AuthorMappingExtension
    {

        public static AuthorDto ToDto(this Author author)
        {
            return new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Biography = author.Biography,
                Books = author.Books?.Select(b => b.ToDto()).ToList()
            };
        }

        public static Author ToEntity(this CreateAuthorDto dto)
        {
            return new Author
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Biography = dto.Biography
            };
        }

        public static void UpdateFromDto(this Author author, UpdateAuthorDto dto)
        {
            author.Name = dto.Name;
            author.Biography = dto.Biography;
        } 
    }
}
