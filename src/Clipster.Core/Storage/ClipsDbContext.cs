using Clipster.Core.Clips;

using Microsoft.EntityFrameworkCore;

namespace Clipster.Core.Storage;

public sealed class ClipsDbContext(DbContextOptions<ClipsDbContext> options) : DbContext(options)
{
    public DbSet<Clip> Clips => Set<Clip>();
}
