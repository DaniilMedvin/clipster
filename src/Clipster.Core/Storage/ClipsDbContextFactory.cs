using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Clipster.Core.Storage;

// Нужна только команде dotnet ef: через неё она создаёт контекст, когда пишет миграции
public sealed class ClipsDbContextFactory : IDesignTimeDbContextFactory<ClipsDbContext>
{
    public ClipsDbContext CreateDbContext(string[] args)
    {
        DbContextOptions<ClipsDbContext> options = new DbContextOptionsBuilder<ClipsDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        return new ClipsDbContext(options);
    }
}
