using System.Collections.ObjectModel;

using Clipster.Core.Storage;

namespace Clipster.Core.Clips;

public sealed class ClipHistory
{
    // Закреплённые в лимит не входят и сами не удаляются
    public const int HistoryLimit = 1000;

    private readonly ClipRepository _repository;
    private readonly ObservableCollection<Clip> _clips;

    // Отдельно от списка: удалённая запись ещё лежит в буфере, и без этого опрос вернул бы её обратно
    private string? _lastText;

    public ClipHistory(ClipRepository repository)
    {
        _repository = repository;
        _clips = new ObservableCollection<Clip>(repository.GetAll());
        _lastText = _clips.MaxBy(clip => clip.Id)?.Text;
        Clips = new ReadOnlyObservableCollection<Clip>(_clips);
    }

    // Сначала закреплённые, внутри каждой группы новые сверху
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
        _clips.Insert(GetPosition(clip), clip);
        _lastText = text;

        await DeleteOverLimitAsync(ct);
        return true;
    }

    public async Task TogglePinAsync(Clip clip, CancellationToken ct = default)
    {
        Clip toggled = clip with { IsPinned = !clip.IsPinned };
        await _repository.UpdateAsync(toggled, ct);

        int index = _clips.IndexOf(clip);
        _clips[index] = toggled;
        _clips.Move(index, GetPosition(toggled));
    }

    public async Task EditTextAsync(Clip clip, string text, CancellationToken ct = default)
    {
        int index = _clips.IndexOf(clip);
        bool isDeleted = index < 0;
        if (isDeleted || string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        Clip edited = clip with { Text = text };
        await _repository.UpdateAsync(edited, ct);
        _clips[index] = edited;
    }

    public async Task DeleteAsync(Clip clip, CancellationToken ct = default)
    {
        await _repository.DeleteAsync(clip, ct);
        _clips.Remove(clip);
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
            await DeleteAsync(clip, ct);
        }
    }

    // Место записи в списке — сколько других записей должно стоять выше неё
    private int GetPosition(Clip clip)
    {
        return _clips.Count(other => other.IsPinned == clip.IsPinned ? other.Id > clip.Id : other.IsPinned);
    }
}
