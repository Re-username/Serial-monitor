# Serial Plotter — Blazor

Новая версия интерфейса Serial Plotter на **MAUI Blazor Hybrid** (.NET 10, `net10.0-windows`).
Окно Windows нативное, весь UI написан на Blazor/HTML/CSS, графики рисуются в SVG.
Старый WinForms-проект удалён; основной документ — [../README.md](../README.md).

## Требования

- Windows 10/11 x64
- .NET 10 SDK с workload `maui-windows`

## Сборка и запуск

Из корня репозитория:

```powershell
dotnet build Blazor\SerialPlotter.Blazor.csproj -c Release
dotnet run --project Blazor\SerialPlotter.Blazor.csproj -c Release
```

## Публикация

```powershell
dotnet publish Blazor\SerialPlotter.Blazor.csproj -c Release -r win-x64 --self-contained true -o Blazor\publish
```

Результат — `Blazor\publish\SerialPlotter.exe` рядом с DLL и ресурсами MAUI / Windows App SDK.

### Single-file SFX

Штатный `PublishSingleFile` для MAUI/WinUI не используется: такой exe падает с SxS-ошибкой.
Вместо него собирается SFX-лаунчер на .NET Framework 4.7.2, который при первом запуске
распаковывает self-contained приложение в `%LOCALAPPDATA%\SerialPlotter\App`.

```powershell
dotnet publish Blazor\SerialPlotter.Blazor.csproj -c Release -r win-x64 --self-contained true -o Blazor\publish
Compress-Archive -Path Blazor\publish\* -DestinationPath Blazor\tools\sfxstub\app.zip -Force
dotnet build Blazor\tools\sfxstub\sfxstub.csproj -c Release
```

Готовый один файл: `Blazor\tools\sfxstub\bin\Release\net472\SerialPlotter.exe`.

## Возможности

- COM-порт: подключение, бодрейт, DTR, кодировки, отправка строк, обновление списка портов.
- Симулятор сигналов и совместная работа порта с симулятором.
- Каналы: имена, цвета, видимость, толщина, тип линии, сглаживание.
- Режимы: время/XY, полярный, 3D, FFT (включая нотную шкалу под осью частот).
- Навигация: зум, панорама, маркеры A/B, сброс вида.
- Консоль входящих/исходящих строк с изменяемой высотой.
- Экспорт PNG/SVG/CSV (с выбором отрезка по X/Y).
- Пять тем: светлая, тёмная, cyberpunk, Windows XP, аниме (`F12` или «Инструменты → Тема»).
- Настройки в `%AppData%/SerialPlotter/settings.json`, язык RU/EN.

## Demo-запуск для визуальной проверки

```powershell
$env:SERIALPLOTTER_DEMO="Time"        # Time / Polar / ThreeD / Fft
$env:SERIALPLOTTER_THEME="cyberpunk"  # light / dark / cyberpunk / winxp / anime
$env:SERIALPLOTTER_TOOLS="1"          # открыть меню «Инструменты»
$env:SERIALPLOTTER_CONSOLE="150"      # высота консоли, px
.\Blazor\publish\SerialPlotter.exe
```

Скриншоты последнего визуального прогона лежат в [`screenshots/`](screenshots/).
