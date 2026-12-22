# Clipster

[English](README.md) | **Русский**

Менеджер буфера обмена для Linux (GNOME) и Windows. Запоминает весь скопированный текст, хранит историю после перезагрузки и показывает её по `Ctrl+Shift+B`.

| История | Поиск (тёмная тема) |
|---|---|
| ![Окно истории с закреплённой записью](docs/images/history.png) | ![Поиск по слову git](docs/images/search.png) |

## Возможности

- История в SQLite: последние 1000 записей, закреплённые хранятся без ограничения
- Поиск на лету
- Закрепление, изменение и удаление записей
- Работа из трея, автозапуск при входе в систему
- Светлая и тёмная тема — по системе

Сохраняется только текст, картинки и файлы — нет.

## Установка

.NET ставить не нужно, он внутри программы.

### Windows (x64)

1. Скачайте [clipster-win-x64.zip](https://github.com/DaniilMedvin/clipster/releases/latest/download/clipster-win-x64.zip) и распакуйте архив целиком.
2. Запустите `install.cmd` из распакованной папки.

Файл не подписан, поэтому Windows может показать «Система Windows защитила ваш компьютер»: нажмите **Подробнее → Выполнить в любом случае**.

`install.cmd` копирует программу в `%LOCALAPPDATA%\Programs\Clipster`, включает автозапуск и запускает Clipster. Права администратора не нужны. Если `Ctrl+Shift+B` занято другой программой, открывайте окно через значок в трее.

### Linux (x64, GNOME)

```bash
curl -LO https://github.com/DaniilMedvin/clipster/releases/latest/download/clipster-linux-x64.tar.gz
tar -xzf clipster-linux-x64.tar.gz
./clipster/install.sh
~/.local/bin/clipster
```

`install.sh` копирует программу в `~/.local/bin/clipster`, включает автозапуск и добавляет в GNOME ярлык `Ctrl+Shift+B`. Права root не нужны.

Чтобы видеть значок в трее, включите расширение GNOME [AppIndicator Support](https://extensions.gnome.org/extension/615/appindicator-support/). Без него программа тоже работает, окно открывается по ярлыку.

Поменять сочетание клавиш: Настройки → Клавиатура → Комбинации клавиш → Дополнительные комбинации → Clipster.

**Обновление:** закройте Clipster через «Выход» в трее, повторите установку и запустите снова.

## Клавиши

| Клавиша | Действие |
|---|---|
| `Ctrl+Shift+B` | Открыть окно |
| `↑` / `↓` | Выбрать запись |
| `Enter` или двойной клик | Скопировать запись и спрятать окно |
| `Ctrl+P` | Закрепить или открепить |
| `Ctrl+E` | Изменить: `Ctrl+Enter` — сохранить, `Esc` — отменить |
| `Ctrl+Delete` | Удалить |
| `Esc` | Спрятать окно |

То же самое доступно мышью: кнопки 📌, ✎ и ✕ в строке записи.

После `Enter` запись лежит в буфере: вставьте её как обычно, `Ctrl+V`.

## Где хранятся данные

- Linux: `~/.local/share/clipster/clipster.db`
- Windows: `%LOCALAPPDATA%\clipster\clipster.db`

Данные никуда не отправляются. Папка лежит в вашем профиле и закрыта от других обычных пользователей.

⚠️ База не зашифрована, и скопированные пароли тоже попадают в историю. Удаляйте такие записи через `Ctrl+Delete`.

## Удаление

Сначала закройте Clipster через «Выход» в трее.

**Windows:** удалите папки `%LOCALAPPDATA%\Programs\Clipster` и `%LOCALAPPDATA%\clipster` (вся история), затем отключите Clipster в Диспетчере задач → Автозагрузка.

**Linux:** удалите ярлык в настройках клавиатуры, затем:

```bash
rm ~/.local/bin/clipster ~/.config/autostart/clipster.desktop
rm -r ~/.local/share/clipster   # вся история
```

## Сборка из исходников

Нужен .NET SDK 10.

```bash
git clone https://github.com/DaniilMedvin/clipster.git
cd clipster
dotnet test
dotnet run --project src/Clipster.App   # запустить
./scripts/install.sh                    # собрать и установить (Linux)
```

Стек: .NET 10, Avalonia 12, CommunityToolkit.Mvvm, EF Core + SQLite, xUnit.
