using System.Collections.Specialized;

using Avalonia.Input.Platform;

using Clipster.Core.Clips;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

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

    // Запись, которую сейчас меняют; null — обычный режим со списком
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEditing))]
    public partial Clip? EditedClip { get; private set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveEditCommand))]
    public partial string EditedText { get; set; } = "";

    public bool IsEditing => EditedClip is not null;

    private bool CanSaveEdit => !string.IsNullOrWhiteSpace(EditedText);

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

    // Без параметра команда работает с выбранной записью (клавиатура), с параметром — с записью под кнопкой
    [RelayCommand]
    private async Task TogglePinAsync(Clip? clip)
    {
        clip ??= SelectedClip;
        if (clip is not null)
        {
            await _history.TogglePinAsync(clip);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(Clip? clip)
    {
        clip ??= SelectedClip;
        if (clip is not null)
        {
            await _history.DeleteAsync(clip);
        }
    }

    [RelayCommand]
    private void StartEdit(Clip? clip)
    {
        clip ??= SelectedClip;
        if (clip is null)
        {
            return;
        }

        SelectedClip = clip;
        EditedText = clip.Text;
        EditedClip = clip;
    }

    [RelayCommand(CanExecute = nameof(CanSaveEdit))]
    private async Task SaveEditAsync()
    {
        if (EditedClip is not null)
        {
            await _history.EditTextAsync(EditedClip, EditedText);
            EditedClip = null;
        }
    }

    [RelayCommand]
    private void CancelEdit()
    {
        EditedClip = null;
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
        int selectedIndex = selected is null ? 0 : Clips.ToList().IndexOf(selected);
        Clips = _history.Search(SearchText);

        // Выбранную удалили — выбираем соседнюю на том же месте
        SelectedClip = Clips.FirstOrDefault(clip => clip.Id == selected?.Id)
            ?? Clips.ElementAtOrDefault(selectedIndex)
            ?? Clips.LastOrDefault();
    }
}
