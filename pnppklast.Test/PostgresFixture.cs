using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.EntityFrameworkCore;
using pnppklast.Data;

namespace pnppklast.Tests;

public sealed class PostgresFixture : IAsyncLifetime
{
    public IContainer Container { get; private set; } = null!;
    public DbContextOptions<LibraryDbContext> Options { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        Container = new ContainerBuilder()
            .WithImage("postgres:16-alpine")
            .WithEnvironment("POSTGRES_USER", "postgres")
            .WithEnvironment("POSTGRES_PASSWORD", "postgres")
            .WithEnvironment("POSTGRES_DB", "testdb")
            .WithPortBinding(0, 5432) // случайный свободный порт хоста
            .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(5432))
            .Build();

        await Container.StartAsync();

        var host = "localhost";
        var port = Container.GetMappedPublicPort(5432);
        var cs = $"Host={host};Port={port};Database=testdb;Username=postgres;Password=postgres";

        Options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseNpgsql(cs)
            .Options;

        using var ctx = new LibraryDbContext(Options);
        await ctx.Database.EnsureCreatedAsync();   
    }

    public async Task DisposeAsync()
    {
        if (Container is not null) await Container.DisposeAsync();
    }
}
