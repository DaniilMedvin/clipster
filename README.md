# Clipster

**English** | [Русский](README.ru.md)

A clipboard manager for Linux (GNOME). It remembers all the text you copy, keeps the history across reboots and shows it when you press `Ctrl+Shift+B`.

| History | Search (dark theme) |
|---|---|
| ![History window with a pinned clip](docs/images/history.png) | ![Searching for the word git](docs/images/search.png) |

## Features

- History stored in SQLite: the last 1000 clips, pinned clips are kept without a limit
- Instant search
- Pin, edit and delete clips
- Lives in the tray and starts when you log in
- Light and dark theme, following the system

Only text is saved, not images or files. The interface is in Russian.

## Installation

You need Linux x64 with GNOME. There is no need to install .NET, it is bundled.

```bash
curl -LO https://github.com/DaniilMedvin/clipster/releases/latest/download/clipster-linux-x64.tar.gz
tar -xzf clipster-linux-x64.tar.gz
./clipster/install.sh
~/.local/bin/clipster
```

`install.sh` copies the app to `~/.local/bin/clipster`, enables autostart and adds the `Ctrl+Shift+B` shortcut to GNOME. Root is not required.

To see the tray icon, enable the [AppIndicator Support](https://extensions.gnome.org/extension/615/appindicator-support/) GNOME extension. The app works without it too: use the shortcut to open the window.

To change the shortcut: Settings → Keyboard → View and Customize Shortcuts → Custom Shortcuts → Clipster.

**Updating:** quit Clipster with "Выход" (Exit) in the tray menu, repeat the installation and start it again. Your history is kept.

## Keys

| Key | Action |
|---|---|
| `Ctrl+Shift+B` | Open the window |
| `↑` / `↓` | Select a clip |
| `Enter` or double click | Copy the clip and hide the window |
| `Ctrl+P` | Pin or unpin |
| `Ctrl+E` | Edit: `Ctrl+Enter` to save, `Esc` to cancel |
| `Ctrl+Delete` | Delete |
| `Esc` | Hide the window |

You can also use the mouse: every clip has 📌, ✎ and ✕ buttons.

After `Enter` the clip is in the clipboard: paste it as usual with `Ctrl+V`.

## Where the data is stored

In `~/.local/share/clipster/clipster.db`. Nothing is sent anywhere, and only your user can access the folder.

⚠️ The database is not encrypted, and copied passwords end up in the history too. Delete such clips with `Ctrl+Delete`.

## Uninstalling

Quit Clipster with "Выход" (Exit) in the tray menu, remove the shortcut in the keyboard settings, then run:

```bash
rm ~/.local/bin/clipster ~/.config/autostart/clipster.desktop
rm -r ~/.local/share/clipster   # the whole history
```

## Building from source

You need the .NET SDK 10.

```bash
git clone https://github.com/DaniilMedvin/clipster.git
cd clipster
dotnet test
dotnet run --project src/Clipster.App   # run
./scripts/install.sh                    # build and install
```

Stack: .NET 10, Avalonia 12, CommunityToolkit.Mvvm, EF Core + SQLite, xUnit.
