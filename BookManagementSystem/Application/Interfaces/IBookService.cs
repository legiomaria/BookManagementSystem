using BookManagementSystem.Domain.DTOs;

namespace BookManagementSystem.Application.Interfaces
{
    public interface IBookService
    {
        Task<PaginatedResponse<BookDto>> GetBooksAsync(BookQueryParameter parameter);

        Task<PaginatedResponse<BookDto>> SearchAuthorsAsync(string searchTerm, int pageNumber, int pageSize);

        Task<BookDto> GetBookByIdAsync(Guid id);

        Task<BookDto> CreateBookAsync(CreateBookDto createBookDto);

        Task<BookDto> UpdateBookAsync(Guid id, UpdateBookDto updateBookDto);

        Task<BookDto> DeleteBookAsync(Guid id);
    }
}
