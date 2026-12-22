using System.Collections.ObjectModel;

using Clipster.Core.Storage;

namespace Clipster.Core.Clips;

public sealed class ClipHistory
{
    // Закреплённые в лимит не входят и сами не удаляются
    public const int HistoryLimit = 1000;

    private readonly ClipRepository _repository;
    private readonly ObservableCollection<Clip> _clips;
    private string? _lastText;

    public ClipHistory(ClipRepository repository)
    {
        _repository = repository;
        _clips = new ObservableCollection<Clip>(repository.GetAll());
        _lastText = _clips.FirstOrDefault()?.Text;
        Clips = new ReadOnlyObservableCollection<Clip>(_clips);
    }

    // Новые записи сверху: индекс 0 — последняя скопированная
    public ReadOnlyObservableCollection<Clip> Clips { get; }

    public async Task<bool> TryAddAsync(string? text, DateTimeOffset copiedAt, CancellationToken ct = default)
    {
        bool isSameAsLast = text == _lastText;
        if (string.IsNullOrWhiteSpace(text) || isSameAsLast)
        {
            return false;
        }

        var clip = new Clip { Text = text, CopiedAt = copiedAt };
        await _repository.AddAsync(clip, ct);
        _clips.Insert(0, clip);
        _lastText = text;

        await DeleteOverLimitAsync(ct);
        return true;
    }

    public IReadOnlyList<Clip> Search(string searchText)
    {
        return _clips
            .Where(clip => clip.Text.Contains(searchText.Trim(), StringComparison.CurrentCultureIgnoreCase))
            .ToList();
    }

    private async Task DeleteOverLimitAsync(CancellationToken ct)
    {
        List<Clip> overLimit = _clips.Where(clip => !clip.IsPinned).Skip(HistoryLimit).ToList();
        foreach (Clip clip in overLimit)
        {
            await _repository.DeleteAsync(clip, ct);
            _clips.Remove(clip);
        }
    }
}
