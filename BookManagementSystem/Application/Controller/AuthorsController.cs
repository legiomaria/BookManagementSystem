using BookManagementSystem.Application.Interfaces;
using BookManagementSystem.Domain.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookManagementSystem.Application.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<AuthorDto>>), StatusCodes.Status200OK)]           
        public async Task<IActionResult> GetAll([FromQuery] AuthorQueryParameter queryParameter)
        {
            var authors = await _authorService.GetAuthorsAsync(queryParameter);
            return Ok(ApiResponse<PaginatedResponse<AuthorDto>>.SuccessResponse(authors, "Authors Retrieved Successfully"));
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<AuthorDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<AuthorDto>>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Search([FromQuery] string searchTerm, [FromQuery] int pageNumber = 1, int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return BadRequest(ApiResponse<PaginatedResponse<AuthorDto>>.FailResponse("Search term is required"));
            }

            var authors = await _authorService.SearchAuthorsAsync(searchTerm, pageNumber, pageSize);
            return Ok(ApiResponse<PaginatedResponse<AuthorDto>>.SuccessResponse(authors, "Search Result Retrieved Successfully"));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<AuthorDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<AuthorDto>>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var author = await _authorService.GetAuthorByIdAsync(id);
            return Ok(ApiResponse<AuthorDto>.SuccessResponse(author, "Author Retrieved Successfully"));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<AuthorDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<AuthorDto>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateAuthorDto createAuthorDto)
        {
            var author = await _authorService.CreateAuthorAsync(createAuthorDto);
            var response = ApiResponse<AuthorDto>.SuccessResponse(author, "Author Created Successfully.");

            return CreatedAtAction(nameof(GetById), new {id = author.Id }, response);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<AuthorDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AuthorDto>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<AuthorDto>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAuthorDto updateAuthorDto)
        {
            var author = await _authorService.UpdateAuthorAsync(id, updateAuthorDto);
            return Ok(ApiResponse<AuthorDto>.SuccessResponse(author, "Author Updated Successfully"));
        }

        [HttpDelete]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var author = await _authorService.DeleteAuthorAsync(id);
            return Ok(ApiResponse<object>.SuccessResponse(null!, "Author Deleted Successfully"));
        }

    }
}
