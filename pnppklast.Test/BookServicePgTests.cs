using pnppklast.Data;
using pnppklast.Models;
using pnppklast.Service;


namespace pnppklast.Tests;

public class BookServicePgTests : IClassFixture<PostgresFixture>
{
    private readonly LibraryDbContext _ctx;

    public BookServicePgTests(PostgresFixture fx)
    {
        _ctx = new LibraryDbContext(fx.Options);
    }

    [Fact]
    public async Task GetStatsAsync_ReturnsExpectedCounts_OnPostgres()
    {
        var author = new AuthorEntity { Id = Guid.NewGuid(), Name = "Автор", Country = "RU" };
        _ctx.Authors.Add(author);
        _ctx.Books.AddRange(
            new BookEntity { Id = Guid.NewGuid(), Title = "A", Year = 2000, Genre = "G", IsRead = true, AuthorID = author.Id },
            new BookEntity { Id = Guid.NewGuid(), Title = "B", Year = 2001, Genre = "G", IsRead = true, AuthorID = author.Id },
            new BookEntity { Id = Guid.NewGuid(), Title = "C", Year = 2002, Genre = "G", IsRead = false, AuthorID = author.Id }
        );
        await _ctx.SaveChangesAsync();

        var service = new BookService(_ctx);

        var stats = await service.GetStatsAsync();

        Assert.Equal(2, stats.Read);
        Assert.Equal(1, stats.Unread);
    }
}
