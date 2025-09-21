using Microsoft.AspNetCore.Mvc;
using pnppklast.Models;
using pnppklast.Repositories;
using pnppklast.Service;

namespace pnppklast.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _repo;
        private readonly BookService _service;

        public BooksController(IBookRepository repo, BookService service)
        {
            _repo = repo;
            _service = service;
        }

        // GET /api/books
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _repo.GetWithAuthors();
            return Ok(books);
        }

        // GET /api/books/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var book = await _repo.GetByID(id);
            return book is null ? NotFound() : Ok(book);
        }

        // POST /api/books
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BookEntity dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest("Title is required");

            await _repo.Add(Guid.NewGuid(), dto.AuthorID, dto.Title, dto.Year, dto.Genre, dto.IsRead);
            return NoContent();
        }

        // PUT /api/books/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] BookEntity dto)
        {
            if (id == Guid.Empty) return BadRequest("Invalid id");

            await _repo.Update(id, dto.AuthorID, dto.Title, dto.Year, dto.Genre, dto.IsRead);
            return NoContent();
        }

        // DELETE /api/books/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _repo.Delete(id);
            return NoContent();
        }

        // GET /api/books/stats
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var stats = await _service.GetStatsAsync();
            return Ok(stats);
        }
    }
}
