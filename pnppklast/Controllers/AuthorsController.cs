using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pnppklast.Data;
using pnppklast.Models;

namespace pnppklast.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly LibraryDbContext _db;
        public AuthorsController(LibraryDbContext db) => _db = db;

        // GET /api/authors
        [HttpGet]
        public Task<List<AuthorEntity>> GetAll() =>
            _db.Authors
               .Include(a => a.Books)
               .ToListAsync();

        // POST /api/authors
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AuthorEntity author)
        {
            author.Id = Guid.NewGuid();
            _db.Authors.Add(author);
            await _db.SaveChangesAsync();
            return Ok(author);
        }

        // PUT /api/authors/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] AuthorEntity author)
        {
            author.Id = id;
            _db.Authors.Update(author);
            await _db.SaveChangesAsync();
            return Ok(author);
        }

        // DELETE /api/authors/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var author = await _db.Authors.FindAsync(id);
            if (author != null)
            {
                _db.Authors.Remove(author);
                await _db.SaveChangesAsync();
            }
            return NoContent();
        }
    }
}
