using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using pnppklast.Models;

namespace pnppklast.Configurations
{
    public class BooksConfiguration : IEntityTypeConfiguration<BookEntity>
    {
        public void Configure(EntityTypeBuilder<BookEntity> builder)
        {
            builder.HasKey(b => b.Id);

            builder.HasOne(b => b.Author)           // связь, много книг может иметь одного автора. Можно продублировать связь, чтобы себя предостеречь)))
                   .WithMany(a => a.Books)
                   .HasForeignKey(b => b.AuthorID);  // первичный ключ для связи таблички авторов и книг
        }
    }
}
