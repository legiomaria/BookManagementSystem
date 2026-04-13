using BookManagementSystem.Application.Interfaces;
using BookManagementSystem.Domain.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookManagementSystem.Application.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<BookDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] BookQueryParameter queryParameter)
        {
            var books = await _bookService.GetBooksAsync(queryParameter);
            return Ok(ApiResponse<PaginatedResponse<BookDto>>.SuccessResponse(books, "Books Retrieved Successfully"));
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<BookDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<BookDto>>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Search([FromQuery] string searchTerm, int pageNumber = 1, int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return BadRequest(ApiResponse<PaginatedResponse<BookDto>>.FailResponse("Search term is required"));
            }

            var books = await _bookService.SearchAuthorsAsync(searchTerm, pageNumber, pageSize);
            return Ok(ApiResponse<PaginatedResponse<BookDto>>.SuccessResponse(books, "Search Result Retrieved Successfully"));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<BookDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<BookDto>>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            return Ok(ApiResponse<BookDto>.SuccessResponse(book, "Book Retrieved Successfully "));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateBookDto createBookDto)
        {
            var book = await _bookService.CreateBookAsync(createBookDto);
            var response = ApiResponse<BookDto>.SuccessResponse(book, "Book Created Successfully.");
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, response);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBookDto updateBookDto)
        {
            var book = await _bookService.UpdateBookAsync(id, updateBookDto);
            return Ok(ApiResponse<BookDto>.SuccessResponse(book, "Book Updated Successfully"));
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var book = await _bookService.DeleteBookAsync(id);
            return Ok(ApiResponse<BookDto>.SuccessResponse(null!, "Book Deleted Successfully"));
        }

    }
}
