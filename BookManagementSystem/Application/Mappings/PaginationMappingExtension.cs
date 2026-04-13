using BookManagementSystem.Domain.DTOs;

namespace BookManagementSystem.Application.Mappings
{
    public static class PaginationMappingExtension
    {

        public static PaginatedResponse<TDto> ToPaginatedResponse<TEntity, TDto>(
            this IEnumerable<TEntity> items,
            Func<TEntity, TDto> mapper,
            int pageNumber,
            int pageSize,
            int totalCount)
        {
            return new PaginatedResponse<TDto>
            {
                Items = items.Select(mapper),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }
    }
}
