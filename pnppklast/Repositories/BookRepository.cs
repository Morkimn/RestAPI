using Microsoft.EntityFrameworkCore;
using pnppklast.Data;
using pnppklast.Models;

namespace pnppklast.Repositories
{
    public class BooksRepository : IBookRepository
    {
        private readonly LibraryDbContext _dbContext;

        public BooksRepository(LibraryDbContext dbContext)    // оформляется через конструктор ctor,
        {
            _dbContext = dbContext;
        }


        public async Task<List<BookEntity>> GetWithAuthors()        // получить все книги с авторами
        {
            return await _dbContext.Books           // обращаемся к книгам
                .AsNoTracking()                    
                .Include(b => b.Author)              // включая автора
                .ToListAsync();                     // все наши книги приведутся к списку
        }
        public async Task<BookEntity?> GetByID(Guid id)         // получить все книги по id 
        {
            return await _dbContext.Books           // обращаемся к книгам
                .AsNoTracking()
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id);             // включая автора

        }

        public async Task<List<BookEntity>> GetByAuthorName(String name)         // по имени автора   
        {
            var query = _dbContext.Books
                .AsNoTracking()
                .Include(b => b.Author)
                .AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(b => b.Author!.Name.Contains(name));
            }
            return await query.ToListAsync();
        }

        public async Task Add(Guid id, Guid AuthorId, string title, int year, string genre, bool isread)
        {
            var Book = new BookEntity
            {
                Id = Guid.NewGuid(),
                Title = title,
                AuthorID = AuthorId,
                Year = year,
                Genre = genre,
                IsRead = isread
            };
            await _dbContext.AddAsync(Book);
            await _dbContext.SaveChangesAsync();
        }


        public async Task Update(Guid id, Guid AuthorId, string title, int year, string genre, bool isread)
        {
            await _dbContext.Books
                .Where(b => b.Id == id)
                .ExecuteUpdateAsync(s => s
                .SetProperty(b => b.Title, title)
                .SetProperty(b => b.AuthorID, AuthorId)
                .SetProperty(b => b.Year, year)
                .SetProperty(b => b.Genre, genre)
                .SetProperty(b => b.IsRead, isread));
        }

        public async Task Delete(Guid id)
        {
            await _dbContext.Books
                .Where(b => b.Id == id)
                .ExecuteDeleteAsync();
        }



    }
}
