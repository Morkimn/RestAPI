using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using pnppklast.Models;

namespace pnppklast.Configurations
{
    public class AuthorsConfiguration : IEntityTypeConfiguration<AuthorEntity>
    {
        public void Configure(EntityTypeBuilder<AuthorEntity> builder)
        {
            builder.HasKey(a => a.Id);

            builder.HasMany(a => a.Books)       // связь, много книг может иметь одного автора
                .WithOne(b => b.Author);
        }
    }
}
// настройка для базы данных