using System;

using Avalonia;
using Avalonia.Controls;

using Clipster.App.Services;

namespace Clipster.App;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        // Уже запущены (например, нажат ярлык Ctrl+Shift+V): просим показать окно и выходим
        using Mutex mutex = SingleInstance.Acquire(out bool isFirst);
        if (!isFirst)
        {
            SingleInstance.SignalRunning();
            return;
        }

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args, ShutdownMode.OnExplicitShutdown);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
