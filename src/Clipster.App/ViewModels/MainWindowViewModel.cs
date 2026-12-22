using System.Collections.Specialized;

using Avalonia.Input.Platform;

using Clipster.Core.Clips;

using CommunityToolkit.Mvvm.ComponentModel;

namespace Clipster.App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ClipHistory _history;
    private readonly IClipboard _clipboard;

    public MainWindowViewModel(ClipHistory history, IClipboard clipboard)
    {
        _history = history;
        _clipboard = clipboard;
        ((INotifyCollectionChanged)history.Clips).CollectionChanged += (_, _) => Refresh();
        Refresh();
    }

    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsHistoryEmpty), nameof(IsNothingFound))]
    public partial IReadOnlyList<Clip> Clips { get; private set; } = [];

    [ObservableProperty]
    public partial Clip? SelectedClip { get; set; }

    public bool IsHistoryEmpty => _history.Clips.Count == 0;

    public bool IsNothingFound => !IsHistoryEmpty && Clips.Count == 0;

    public async Task<bool> TryCopySelectedAsync()
    {
        if (SelectedClip is null)
        {
            return false;
        }

        await _clipboard.SetTextAsync(SelectedClip.Text);
        return true;
    }

    // Окно открывают заново: прошлый поиск не нужен, выбрана верхняя запись
    public void Reset()
    {
        SearchText = "";
        SelectedClip = Clips.FirstOrDefault();
    }

    partial void OnSearchTextChanged(string value)
    {
        Refresh();
        SelectedClip = Clips.FirstOrDefault();
    }

    private void Refresh()
    {
        // Запоминаем выбор до смены списка: ListBox при смене сбрасывает его в null
        Clip? selected = SelectedClip;
        Clips = _history.Search(SearchText);
        SelectedClip = Clips.FirstOrDefault(clip => clip.Id == selected?.Id) ?? Clips.FirstOrDefault();
    }
}
