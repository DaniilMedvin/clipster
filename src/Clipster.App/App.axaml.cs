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
using Clipster.Core.Storage;

using Microsoft.EntityFrameworkCore;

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
            ClipHistory history = OpenHistory();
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

    private static ClipHistory OpenHistory()
    {
        // ~/.local/share/clipster на Linux
        string dataFolder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData,
                Environment.SpecialFolderOption.Create),
            "clipster");
        CreatePrivateFolder(dataFolder);

        DbContextOptions<ClipsDbContext> options = new DbContextOptionsBuilder<ClipsDbContext>()
            .UseSqlite($"Data Source={Path.Combine(dataFolder, "clipster.db")}")
            .Options;
        var repository = new ClipRepository(options);
        repository.Migrate();

        return new ClipHistory(repository);
    }

    private static void CreatePrivateFolder(string path)
    {
        if (OperatingSystem.IsWindows())
        {
            Directory.CreateDirectory(path);
            return;
        }

        // Права 700: в истории бывают пароли, другим пользователям её не читать
        Directory.CreateDirectory(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }
}
