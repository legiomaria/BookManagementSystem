using BookManagementSystem.Application.Interfaces;
using BookManagementSystem.Application.Mappings;
using BookManagementSystem.Domain.DTOs;
using BookManagementSystem.Domain.Model;
using BookManagementSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Application.Services
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _context;

        public BookService(ApplicationDbContext context)
        {
           _context = context;
        }

        public async Task<PaginatedResponse<BookDto>> GetBooksAsync(BookQueryParameter queryParameter)
        {
            var query = _context.Books
                .Include(b => b.Author)
                .AsQueryable();

            query = ApplySearch(query, queryParameter.SearchTerm);
            query = ApplySorting(query, queryParameter.sortBy, queryParameter.SortDescending);
            query = ApplyFiltering(query, queryParameter);
            
            var totalCount = await query.CountAsync();

            var books = await query
                .Skip((queryParameter.PageNumber  - 1) + queryParameter.PageSize)
                .Take(queryParameter.PageSize)
                .ToListAsync();

            return books.ToPaginatedResponse(
                a => a.ToDto(),
                queryParameter.PageNumber,
                queryParameter.PageSize,
                totalCount
            );
        }

        public async Task<PaginatedResponse<BookDto>> SearchAuthorsAsync(string searchTerm, int pageNumber, int pageSize)
        {
            var query = _context.Books
                .Include(b => b.Author)
                .AsQueryable();

            query = ApplySearch(query,searchTerm);
            query = ApplySorting(query, "Title", false);

            var totalCount = await query.CountAsync();
            if (totalCount == 0)
            {
                throw new KeyNotFoundException($"No books found matching {searchTerm}");
            }

            var books = await query
                .Skip((pageNumber - 1) +  pageSize)
                .Take(pageSize)
                .ToListAsync();

            return books.ToPaginatedResponse(
                a => a.ToDto(),
                pageNumber,
                pageSize,
                totalCount
            );
        }

        public async Task<BookDto> GetBookByIdAsync(Guid id)
        {
            var book = await _context.Books
                 .FirstOrDefaultAsync(x => x.Id == id) ??
                 throw new KeyNotFoundException($"Book with ID {id} not found");

            return book.ToDto();
        }

        public async Task<BookDto> CreateBookAsync(CreateBookDto createBookDto)
        {
            var book = createBookDto.ToEntity();
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return book.ToDto();
        }

        public async Task<BookDto> UpdateBookAsync(Guid id, UpdateBookDto updateBookDto)
        {
            var book = await _context.Books.FindAsync(id) ??
                throw new KeyNotFoundException($"Book With ID {id} not found");

            book.UpdateFromDto(updateBookDto);
            await _context.SaveChangesAsync();
            return book.ToDto();
        }

        public async Task<BookDto> DeleteBookAsync(Guid id)
        {
            var book = await _context.Books.FindAsync(id) ??
                throw new KeyNotFoundException($"Book With ID {id} not found");

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return book.ToDto();
        }    

        #region Private Methods  
        
        private static IQueryable<Book> ApplySorting(IQueryable<Book> query, string? sortBy, bool descending)
        {
            return sortBy?.ToLower() switch
            {
                "PublicationDate" => descending ? query.OrderByDescending(b => b.PublicationDate)
                : query.OrderBy(b  => b.PublicationDate),

                "AuthorName" => descending ? query.OrderByDescending(b => b.Author!.Name)
                : query.OrderBy(b => b.Author!.Name),

                _ => descending ? query.OrderByDescending(b => b.Title)
                : query.OrderBy(b => b.Title),
            };
        }

        private static IQueryable<Book> ApplyFiltering(IQueryable<Book> query, BookQueryParameter queryParameter)
        {
            if (queryParameter.AuthorId.HasValue)
            {
                query = query.Where(b => b.AuthorId == queryParameter.AuthorId.Value);
            }

            if (queryParameter.PublishedFrom.HasValue)
            {
                query = query.Where(b => b.PublicationDate >= queryParameter.PublishedFrom.Value);
            }

            if (queryParameter.PublishedTo.HasValue)
            {
                query = query.Where(b => b.PublicationDate <= queryParameter.PublishedTo.Value);
            }

            return query;
        }

        private static IQueryable<Book> ApplySearch(IQueryable<Book> query, string? searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return query;
            }

            var term = searchTerm.ToLower();

            return query.Where(b => b.Title.Contains(term)
            || b.Description.Contains(term)
            || b.Author!= null && b.Author.Name.ToLower().Contains(term));
        }

        #endregion
    }
}
