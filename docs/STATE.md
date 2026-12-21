# docs/STATE.md

Состояние проекта. **Первый файл, который читает ИИ в начале сессии.**
Обновляется после каждой законченной части.

---

## Кратко

**Что за проект:** менеджер буфера обмена на Avalonia — история в SQLite, поиск, закрепление, вызов по `Ctrl+Shift+V`.
**День:** 1 из 7.
**Что делаем прямо сейчас:** День 1, часть 2 — CI, ветка `feature/d1-solution`.
**Ближайшая цель:** окно со списком на тестовых данных (часть 3).
**Стек:** .NET 10, Avalonia 12, CommunityToolkit.Mvvm, EF Core + SQLite, xUnit.

---

## Готово

День 0 — репозиторий: `.gitignore`, `.editorconfig`, `.gitattributes`, `CLAUDE.md`, `docs/` (PLAN, STATE, DECISIONS, STYLES), шаблон PR.

День 1, часть 1 — D1 (стек, архитектура, Linux основная ОС). `Clipster.slnx`: `src/Clipster.Core`, `src/Clipster.App` (шаблон `avalonia.mvvm`), `tests/Clipster.Tests`. Общие настройки — `Directory.Build.props`, SDK — `global.json`. Сборка без предупреждений, `dotnet format` чистый, окно шаблона запускается.

День 1, часть 2 — CI `.github/workflows/ci.yml`: restore → format → build Release → test на `ubuntu-latest`, SDK из `global.json`. Шаги прогнаны локально; на GitHub не запускался — нет remote.

---

## Технический долг

| Что | Зона | Важность |
|---|---|---|
| — | — | — |

---

## Известные грабли

### 2026-12-21 — шаблон Avalonia и `.editorconfig`
Файлы шаблона `avalonia.mvvm` приходят с CRLF, а `dotnet new editorconfig` ставит `insert_final_newline = false`, что противоречит `STYLES.md`. Помогло: в `.editorconfig` прописать `end_of_line = lf` и `insert_final_newline = true`, затем прогнать `dotnet format`.

---

## Открытые вопросы

| Кому | Вопрос | Поднят |
|---|---|---|
| мне | Нужен ли макет в Figma или верстаем по скриншоту Win+V? | 2026-12-21 |

---

## Как обновлять этот файл

**Что писать:** факт завершения, что стало работать, что сломалось и как чинили, новые вопросы.
**Чего не писать:** пересказ кода, длинные объяснения, планы.
**Размер:** читается за минуту.
**Тон:** телеграфный: «День 3: история в SQLite, переживает перезапуск».
