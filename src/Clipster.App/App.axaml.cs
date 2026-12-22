using System.Linq;

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Input.Platform;
using Avalonia.Markup.Xaml;

using Clipster.App.Services;
using Clipster.App.ViewModels;
using Clipster.App.Views;
using Clipster.Core.Clips;

namespace Clipster.App;

public partial class App : Application
{
    private ClipboardWatcher? _clipboardWatcher;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Одна история на всё приложение: таймер в неё пишет, окно её показывает
            var history = new ClipHistory();
            var mainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(history),
            };
            desktop.MainWindow = mainWindow;

            // Буфер в Avalonia доступен только через окно (TopLevel)
            IClipboard clipboard = mainWindow.Clipboard
                ?? throw new InvalidOperationException("Clipboard is not available on this platform.");
            _clipboardWatcher = new ClipboardWatcher(clipboard, history);
            _clipboardWatcher.Start();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
