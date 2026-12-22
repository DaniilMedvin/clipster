using System.Collections.ObjectModel;

namespace Clipster.Core.Clips;

public sealed class ClipHistory
{
    private readonly ObservableCollection<Clip> _clips = [];

    public ClipHistory()
    {
        Clips = new ReadOnlyObservableCollection<Clip>(_clips);
    }

    // Новые записи сверху: индекс 0 — последняя скопированная
    public ReadOnlyObservableCollection<Clip> Clips { get; }

    public bool TryAdd(string? text, DateTimeOffset copiedAt)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        bool isSameAsLast = _clips.Count > 0 && _clips[0].Text == text;
        if (isSameAsLast)
        {
            return false;
        }

        _clips.Insert(0, new Clip { Text = text, CopiedAt = copiedAt });
        return true;
    }
}
