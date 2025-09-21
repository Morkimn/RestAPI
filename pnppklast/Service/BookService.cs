using Microsoft.EntityFrameworkCore;
using pnppklast.Data;
using pnppklast.Models;

namespace pnppklast.Service
{
    public class BookService
    {
        private readonly LibraryDbContext _db;
        public BookService(LibraryDbContext db) => _db = db;

        public async Task<BookStats> GetStatsAsync()
        {
            var rows = await _db.Set<BookStats>()
                .FromSqlRaw(@"
                SELECT 
                    SUM(CASE WHEN ""IsRead"" = TRUE  THEN 1 ELSE 0 END) AS ""Read"",
                    SUM(CASE WHEN ""IsRead"" = FALSE THEN 1 ELSE 0 END) AS ""Unread""
                FROM ""Books"";
            ")  .AsNoTracking()
                .ToListAsync();

            return rows.FirstOrDefault() ?? new BookStats { Read = 0, Unread = 0 };
        }
    }
}