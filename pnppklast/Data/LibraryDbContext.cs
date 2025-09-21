using Microsoft.EntityFrameworkCore;
using pnppklast.Configurations;
using pnppklast.Models;

namespace pnppklast.Data
{
    public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) //
            : DbContext(options)
    {



        public DbSet<BookEntity> Books { get; set; }        // объявление таблицы
        public DbSet<AuthorEntity> Authors { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)          // срабатывает при создании модели базы, подключаются конфигурации авторов и книг + void ничего не возвращает
        {
            modelBuilder.ApplyConfiguration(new AuthorsConfiguration());
            modelBuilder.ApplyConfiguration(new BooksConfiguration());

            modelBuilder.Entity<BookStats>()
            .HasNoKey()          
            .ToView(null);

            base.OnModelCreating(modelBuilder);
        }
    }
}
// через контекст, код может общаться с постгресом, тобишь применяет конфигурации, запоминает строку подключения и т.д.