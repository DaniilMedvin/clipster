using System.Diagnostics;
using System.IO.Pipes;

namespace Clipster.App.Services;

// Mutex решает, кто первый; подключение к каналу первого экземпляра — сигнал «покажи окно»
public static class SingleInstance
{
    private static readonly string PipeName = $"clipster-{Environment.UserName}";

    // Mutex держим до конца процесса: пока он жив, следующий запуск получит isFirst = false
    public static Mutex Acquire(out bool isFirst)
    {
        // Один на все сессии пользователя: автозапуск и ярлык GNOME запускаются в разных
        var options = new NamedWaitHandleOptions { CurrentUserOnly = true, CurrentSessionOnly = false };
        return new Mutex(initiallyOwned: true, "clipster", options, out isFirst);
    }

    public static void SignalRunning()
    {
        using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out, PipeOptions.CurrentUserOnly);

        // Ждём с запасом: первый экземпляр мог ещё не дойти до открытия канала
        client.Connect(TimeSpan.FromSeconds(10));
    }

    public static async Task ListenAsync(Action onSignal)
    {
        try
        {
            while (true)
            {
                await using var server = new NamedPipeServerStream(
                    PipeName,
                    PipeDirection.In,
                    maxNumberOfServerInstances: 1,
                    PipeTransmissionMode.Byte,
                    PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await server.WaitForConnectionAsync();
                onSignal();
            }
        }
        catch (IOException exception)
        {
            // Без канала не работает только горячая клавиша, трей и история продолжают
            Trace.TraceError($"Single instance pipe failed, hotkey is disabled: {exception}");
        }
    }
}
