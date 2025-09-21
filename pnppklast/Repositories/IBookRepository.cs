using pnppklast.Models;

namespace pnppklast.Repositories
{
    public interface IBookRepository
    {
        Task<List<BookEntity>> GetWithAuthors();
        Task<BookEntity?> GetByID(Guid id);
        Task<List<BookEntity>> GetByAuthorName(string name);

        Task Add(Guid id, Guid AuthorID, string title, int year, string genre, bool IsRead);
        Task Update(Guid id, Guid AuthorID, string title, int year, string genre, bool IsRead);
        Task Delete(Guid id);

    }
}
