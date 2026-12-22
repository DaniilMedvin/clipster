using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

using Clipster.App.ViewModels;

namespace Clipster.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Tunnel: окно видит клавишу раньше поля поиска, иначе оно забрало бы стрелки себе
        AddHandler(KeyDownEvent, OnPreviewKeyDown, RoutingStrategies.Tunnel);
        Deactivated += (_, _) => Hide();
    }

    private MainWindowViewModel ViewModel => (MainWindowViewModel)DataContext!;

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        ViewModel.Reset();
        SearchBox.Focus();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);

        // Крестик прячет окно, а не закрывает: приложение живёт в трее, выход — через его меню
        if (e.CloseReason == WindowCloseReason.WindowClosing)
        {
            e.Cancel = true;
            Hide();
        }
    }

    private async void OnPreviewKeyDown(object? sender, KeyEventArgs e)
    {
        // Handled ставим до await: после него событие уже ушло дальше
        switch (e.Key)
        {
            case Key.Down:
                e.Handled = true;
                MoveSelection(1);
                break;
            case Key.Up:
                e.Handled = true;
                MoveSelection(-1);
                break;
            case Key.P when e.KeyModifiers == KeyModifiers.Control:
                e.Handled = true;
                await ViewModel.TogglePinCommand.ExecuteAsync(null);
                break;
            case Key.Delete when e.KeyModifiers == KeyModifiers.Control:
                e.Handled = true;
                await ViewModel.DeleteCommand.ExecuteAsync(null);
                break;
            case Key.Enter:
                e.Handled = true;
                await CopyAndHideAsync();
                break;
            case Key.Escape:
                e.Handled = true;
                Hide();
                break;
        }
    }

    private async void OnClipDoubleTapped(object? sender, TappedEventArgs e)
    {
        await CopyAndHideAsync();
    }

    private void MoveSelection(int step)
    {
        if (HistoryList.ItemCount == 0)
        {
            return;
        }

        HistoryList.SelectedIndex = Math.Clamp(HistoryList.SelectedIndex + step, 0, HistoryList.ItemCount - 1);
    }

    private async Task CopyAndHideAsync()
    {
        if (await ViewModel.TryCopySelectedAsync())
        {
            Hide();
        }
    }
}
