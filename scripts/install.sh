#!/usr/bin/env bash
# Ставит Clipster текущему пользователю: программа, автозапуск, ярлык Ctrl+Shift+B в GNOME
set -euo pipefail

repo="$(cd "$(dirname "$0")/.." && pwd)"
app="$HOME/.local/bin/clipster"
autostart="${XDG_CONFIG_HOME:-$HOME/.config}/autostart/clipster.desktop"

# Один файл вместе с .NET и нативными библиотеками: на машине ничего ставить не нужно
publish="$(mktemp -d)"
trap 'rm -rf "$publish"' EXIT
dotnet publish "$repo/src/Clipster.App" -c Release -r linux-x64 --self-contained \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=embedded -o "$publish"
install -D -m 755 "$publish/Clipster.App" "$app"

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
