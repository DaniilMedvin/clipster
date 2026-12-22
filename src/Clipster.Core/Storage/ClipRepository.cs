using Clipster.Core.Clips;

using Microsoft.EntityFrameworkCore;

namespace Clipster.Core.Storage;

// Контекст живёт одну операцию: приложение работает неделями, общий копил бы записи в памяти
public sealed class ClipRepository(DbContextOptions<ClipsDbContext> options)
{
    public void Migrate()
    {
        using var db = new ClipsDbContext(options);
        db.Database.Migrate();
    }

    public IReadOnlyList<Clip> GetAll()
    {
        using var db = new ClipsDbContext(options);

        // По Id, а не по CopiedAt: SQLite не умеет сортировать DateTimeOffset, а Id растёт с каждой записью
        return db.Clips
            .AsNoTracking()
            .OrderByDescending(clip => clip.IsPinned)
            .ThenByDescending(clip => clip.Id)
            .ToList();
    }

    public async Task AddAsync(Clip clip, CancellationToken ct = default)
    {
        await using var db = new ClipsDbContext(options);
        db.Clips.Add(clip);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Clip clip, CancellationToken ct = default)
    {
        await using var db = new ClipsDbContext(options);
        db.Clips.Update(clip);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Clip clip, CancellationToken ct = default)
    {
        await using var db = new ClipsDbContext(options);
        await db.Clips.Where(saved => saved.Id == clip.Id).ExecuteDeleteAsync(ct);
    }
}
