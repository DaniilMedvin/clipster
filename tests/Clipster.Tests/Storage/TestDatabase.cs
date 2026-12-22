using Clipster.Core.Clips;
using Clipster.Core.Storage;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Clipster.Tests.Storage;

public sealed class TestDatabase : IDisposable
{
    // База in-memory живёт, пока открыто соединение
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public TestDatabase()
    {
        _connection.Open();
        Repository = new ClipRepository(
            new DbContextOptionsBuilder<ClipsDbContext>().UseSqlite(_connection).Options);
        Repository.Migrate();
    }

    public ClipRepository Repository { get; }

    // Новая история на той же базе — как после перезапуска приложения
    public ClipHistory OpenHistory()
    {
        return new ClipHistory(Repository);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
