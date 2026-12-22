using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

using Clipster.App.ViewModels;

namespace Clipster.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Tunnel: окно видит клавишу раньше поля поиска, иначе оно забрало бы стрелки себе
        AddHandler(KeyDownEvent, OnPreviewKeyDown, RoutingStrategies.Tunnel);
        EditPanel.PropertyChanged += (_, e) =>
        {
            if (e.Property == IsVisibleProperty)
            {
                // Post: поле примет фокус только после того, как панели сменят друг друга
                Dispatcher.UIThread.Post(FocusInput);
            }
        };
        Deactivated += (_, _) => Hide();
    }

    private MainWindowViewModel ViewModel => (MainWindowViewModel)DataContext!;

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        // Окно могло спрятаться посреди правки: начатый текст не теряем
        if (!ViewModel.IsEditing)
        {
            ViewModel.Reset();
        }

        FocusInput();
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
        if (ViewModel.IsEditing)
        {
            OnEditKeyDown(e);
            return;
        }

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
            case Key.E when e.KeyModifiers == KeyModifiers.Control:
                e.Handled = true;
                ViewModel.StartEditCommand.Execute(null);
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

    private void OnEditKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            ViewModel.CancelEditCommand.Execute(null);
            return;
        }

        bool isSave = e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.Control;
        if (isSave)
        {
            e.Handled = true;
            if (ViewModel.SaveEditCommand.CanExecute(null))
            {
                ViewModel.SaveEditCommand.Execute(null);
            }
        }
    }

    private void FocusInput()
    {
        TextBox input = ViewModel.IsEditing ? EditBox : SearchBox;
        input.Focus();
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
