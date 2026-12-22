#!/usr/bin/env bash
# Ставит Clipster текущему пользователю: программа, автозапуск, ярлык Ctrl+Shift+B в GNOME
set -euo pipefail

here="$(cd "$(dirname "$0")" && pwd)"
app="$HOME/.local/bin/clipster"
autostart="${XDG_CONFIG_HOME:-$HOME/.config}/autostart/clipster.desktop"

# В архиве релиза готовый файл лежит рядом со скриптом, из репозитория — собираем
if [[ -f "$here/clipster" ]]; then
  binary="$here/clipster"
else
  publish="$(mktemp -d)"
  trap 'rm -rf "$publish"' EXIT
  # Один файл вместе с .NET и нативными библиотеками: на машине ничего ставить не нужно
  dotnet publish "$here/../src/Clipster.App" -c Release -r linux-x64 --self-contained \
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -o "$publish"
  binary="$publish/Clipster.App"
fi
install -D -m 755 "$binary" "$app"

mkdir -p "$(dirname "$autostart")"
cat > "$autostart" <<DESKTOP
[Desktop Entry]
Type=Application
Name=Clipster
Exec="$app" --hidden
DESKTOP

# Ярлык добавляем к уже настроенным, а не вместо них
keys=org.gnome.settings-daemon.plugins.media-keys
path=/org/gnome/settings-daemon/plugins/media-keys/custom-keybindings/clipster/
list="$(gsettings get "$keys" custom-keybindings)"
if [[ "$list" != *"'$path'"* ]]; then
  if [[ "$list" == "@as []" || "$list" == "[]" ]]; then
    list="['$path']"
  else
    list="${list%]}, '$path']"
  fi
  gsettings set "$keys" custom-keybindings "$list"
fi
gsettings set "$keys.custom-keybinding:$path" name "Clipster"
gsettings set "$keys.custom-keybinding:$path" command "$app --show"
gsettings set "$keys.custom-keybinding:$path" binding "<Control><Shift>b"

echo "Готово: $app"
