using BookManagementSystem.Domain.DTOs;

namespace BookManagementSystem.Application.Interfaces
{
    public interface IAuthorService
    {
        Task<PaginatedResponse<AuthorDto>> GetAuthorsAsync(AuthorQueryParameter queryParameter);

        Task<PaginatedResponse<AuthorDto>> SearchAuthorsAsync(string searchTerm, int pageNumber, int pageSize);

        Task<AuthorDto> GetAuthorByIdAsync(Guid id);

        Task<AuthorDto> CreateAuthorAsync(CreateAuthorDto createAuthorDto);

        Task<AuthorDto> UpdateAuthorAsync(Guid id, UpdateAuthorDto updateAuthorDto);

        Task<AuthorDto> DeleteAuthorAsync(Guid id);
    }
}
