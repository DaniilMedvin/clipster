# docs/STATE.md

Состояние проекта. **Первый файл, который читает ИИ в начале сессии.**
Обновляется после каждой законченной части.

---

## Кратко

**Что за проект:** менеджер буфера обмена на Avalonia — история в SQLite, поиск, закрепление, вызов по `Ctrl+Shift+V`.
**День:** 2 из 7.
**Что делаем прямо сейчас:** пауза. День 2, часть 1 закоммичена и запушена; продолжаем с части 2 в ветке `feature/d2-clipboard`.
**Ближайшая цель:** часть 2 — `DispatcherTimer` раз в 500 мс читает буфер → `ClipHistory.TryAdd`, `MainWindowViewModel` берёт `ClipHistory.Clips` вместо тестовых данных; проверить чтение буфера под XWayland без фокуса. Затем CI до v5 и PR Дня 2.
**Стек:** .NET 10, Avalonia 12, CommunityToolkit.Mvvm, EF Core + SQLite, xUnit.

---

## Готово

День 0 — репозиторий: `.gitignore`, `.editorconfig`, `.gitattributes`, `CLAUDE.md`, `docs/` (PLAN, STATE, DECISIONS, STYLES), шаблон PR.

День 1, часть 1 — D1 (стек, архитектура, Linux основная ОС). `Clipster.slnx`: `src/Clipster.Core`, `src/Clipster.App` (шаблон `avalonia.mvvm`), `tests/Clipster.Tests`. Общие настройки — `Directory.Build.props`, SDK — `global.json`. Сборка без предупреждений, `dotnet format` чистый, окно шаблона запускается.

День 1, часть 2 — CI `.github/workflows/ci.yml`: restore → format → build Release → test на `ubuntu-latest`, SDK из `global.json`. Шаги прогнаны локально; на GitHub не запускался — нет remote.

День 1, часть 3 — модель `Clip` (`Clipster.Core/Clips`), `MainWindowViewModel.Clips` с 5 тестовыми записями, окно 420×560 со списком: текст до 2 строк и время. Размеры — токены из `Styles/Tokens.axaml`. Запуск без ошибок; внешний вид проверяет разработчик.

День 1 влит в `main` (PR #1), CI на GitHub зелёный после перевода репозитория в public.

День 2, часть 1 — `ClipHistory` (`Clipster.Core/Clips`): новые записи сверху, пустые и дубль подряд пропускаются. 7 тестов в `ClipHistoryTests`.

---

## Технический долг

| Что | Зона | Важность |
|---|---|---|
| `actions/checkout` и `setup-dotnet` @v4 на устаревшем Node 20 — поднять до v5 | CI | низкая |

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
