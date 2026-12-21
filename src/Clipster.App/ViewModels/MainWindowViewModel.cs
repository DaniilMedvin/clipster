using System.Collections.ObjectModel;

using Clipster.Core.Clips;

namespace Clipster.App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<Clip> Clips { get; } = CreateSampleClips();

    // TODO(d2): заменить тестовые данные записями из буфера
    private static ObservableCollection<Clip> CreateSampleClips()
    {
        DateTimeOffset now = DateTimeOffset.Now;

        return
        [
            new Clip { Text = "dotnet new avalonia.mvvm -n Clipster.App", CopiedAt = now.AddMinutes(-1) },
            new Clip { Text = "https://docs.avaloniaui.net/docs/basics/data/data-binding", CopiedAt = now.AddMinutes(-5) },
            new Clip
            {
                Text = "Длинная запись, чтобы проверить перенос и обрезку: всё, что копируешь, попадает в историю "
                    + "в SQLite, поиск, закреплённые записи, вызов по горячей клавише Ctrl+Shift+V.",
                CopiedAt = now.AddMinutes(-12),
            },
            new Clip { Text = "Привет!", CopiedAt = now.AddHours(-1) },
            new Clip { Text = "git switch -c feature/d1-solution", CopiedAt = now.AddHours(-3) },
        ];
    }
}
