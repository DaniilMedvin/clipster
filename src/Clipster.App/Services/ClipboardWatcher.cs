using System.Diagnostics;

using Avalonia.Input.Platform;
using Avalonia.Threading;

using Clipster.Core.Clips;

namespace Clipster.App.Services;

public sealed class ClipboardWatcher
{
    private readonly IClipboard _clipboard;
    private readonly ClipHistory _history;
    private readonly DispatcherTimer _timer;

    public ClipboardWatcher(IClipboard clipboard, ClipHistory history)
    {
        _clipboard = clipboard;
        _history = history;

        // Опрос раз в 500 мс: у Avalonia нет события «буфер изменился»
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        _timer.Tick += OnTick;
    }

    public void Start()
    {
        _timer.Start();
    }

    private async void OnTick(object? sender, EventArgs e)
    {
        // Пауза на время чтения: иначе медленное чтение наложится на следующий тик
        _timer.Stop();

        try
        {
            string? text = await _clipboard.TryGetTextAsync();
            await _history.TryAddAsync(text, DateTimeOffset.Now);
        }
        catch (Exception exception)
        {
            // Любая ошибка чтения или записи — пропуск тика: исключение из async void уронило бы приложение
            Trace.TraceWarning($"Clipboard tick failed, skipped: {exception}");
        }
        finally
        {
            _timer.Start();
        }
    }
}
