using BookManagementSystem.Application.Interfaces;
using BookManagementSystem.Application.Mappings;
using BookManagementSystem.Domain.DTOs;
using BookManagementSystem.Domain.Exceptions;
using BookManagementSystem.Domain.Model;
using BookManagementSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Application.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly ApplicationDbContext _context;

        public AuthorService(ApplicationDbContext context)
        {
           _context = context;
        }

        public async Task<PaginatedResponse<AuthorDto>> GetAuthorsAsync(AuthorQueryParameter queryParameter)
        {
            var query = _context.Authors
                .Include(a => a.Books)
                .AsQueryable();

            query = ApplySearch(query, queryParameter.SearchTerm);
            query = ApplySorting(query, queryParameter.SortBy, queryParameter.SortDescending);

            var totalCount = await query.CountAsync();

            var authors = await query
                .Skip((queryParameter.PageNumber - 1) * queryParameter.PageSize)
                .Take(queryParameter.PageSize)
                .ToListAsync();

            return authors.ToPaginatedResponse(
                a => a.ToDto(),
                queryParameter.PageNumber,
                queryParameter.PageSize,
                totalCount
            );
        }

        public async Task<PaginatedResponse<AuthorDto>> SearchAuthorsAsync(string searchTerm, int pageNumber, int pageSize)
        {
           var query = _context.Authors
                .Include(a => a.Books)
                .AsQueryable();

            query = ApplySearch(query, searchTerm);
            query = ApplySorting(query, "Name", false);

            var totalCount = await query.CountAsync();
            if (totalCount == 0)
            {
                throw new NotFoundException($"No author was found matching{searchTerm}");
            }

            var authors = await query
                .Skip((pageNumber - 1) + pageSize)
                .Take(pageSize)
                .ToListAsync();

            return authors.ToPaginatedResponse(
                a => a.ToDto(),
                pageNumber,
                pageSize,
                totalCount
            );
        }

        public async Task<AuthorDto> GetAuthorByIdAsync(Guid id)
        {
            var author = await _context.Authors
                  .FirstOrDefaultAsync(a => a.Id == id) ??
                  throw new NotFoundException($"Author with ID {id} not found");

            return author.ToDto();
        }

        public async Task<AuthorDto> CreateAuthorAsync(CreateAuthorDto createAuthorDto)
        {
           var author = createAuthorDto.ToEntity();
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            return author.ToDto();

        }

        public async Task<AuthorDto> DeleteAuthorAsync(Guid id)
        {
            var author = await _context.Authors.FindAsync(id) ??
                throw new NotFoundException($"Author with ID {id} not found");

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return author.ToDto();
        }

        public async Task<AuthorDto> UpdateAuthorAsync(Guid id, UpdateAuthorDto updateAuthorDto)
        {
            var author = await _context.Authors
                .FirstOrDefaultAsync(a => a.Id == id) ??
                throw new NotFoundException($"Author with ID {id} not found");

            author.UpdateFromDto(updateAuthorDto);
            await _context.SaveChangesAsync();
            return author.ToDto();

        }

        #region Private Methods
        
        private static IQueryable<Author> ApplySorting(IQueryable<Author> query, string? sortBy, bool descending)
        {
            return sortBy?.ToLower() switch
            {
                _ => descending ? query.OrderByDescending(a => a.Name) 
                : query.OrderBy(a => a.Name)
            };
        }

        private static IQueryable<Author> ApplySearch(IQueryable<Author> query, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return query;
            }

            var term = searchTerm.ToLower();

            return query.Where(a => a.Name.ToLower().Contains(term)
            || a.Biography.ToLower().Contains(searchTerm));
        }

        #endregion
    }
}
