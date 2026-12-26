# Serial monitor — COM port monitor and live plotter

*[Русская версия](README.md)*

Live plot of data from an ESP32/STM32/Arduino over a COM port (or from the built-in simulator).
The current version is **Blazor** (MAUI Blazor Hybrid: native Windows window + HTML/CSS/SVG UI).
The old WinForms project that used to live in the repository root has been removed.

The app reads comma-separated lines (`v1,v2,...`) from a serial port and draws them in real time:
time / XY plot, polar mode, 3D trajectory and FFT spectrum.

## Requirements

- Windows 10/11 x64 with WebView2 Runtime (already present on Windows 11)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) with the `maui-windows` workload
  (`dotnet workload install maui-windows`) — to build from source

## Build and run

```powershell
# build
dotnet build Blazor\SerialMonitor.Blazor.csproj -c Release

# run
dotnet run --project Blazor\SerialMonitor.Blazor.csproj -c Release
```

Self-contained distribution build (no .NET required on the target machine):

```powershell
dotnet publish Blazor\SerialMonitor.Blazor.csproj -c Release -r win-x64 --self-contained true -o Blazor\publish
```

The result is `Blazor\publish\SerialMonitor.exe` next to the MAUI / Windows App SDK DLLs and resources.

### Single-file SFX launcher

The stock `PublishSingleFile` is not used for MAUI/WinUI (it fails with an SxS error). Instead a small
.NET Framework 4.7.2 SFX launcher extracts the self-contained app to `%LOCALAPPDATA%\SerialMonitor\App`
on first run.

```powershell
dotnet publish Blazor\SerialMonitor.Blazor.csproj -c Release -r win-x64 --self-contained true -o Blazor\publish
Compress-Archive -Path Blazor\publish\* -DestinationPath Blazor\tools\sfxstub\app.zip -Force
dotnet build Blazor\tools\sfxstub\sfxstub.csproj -c Release
```

Single-file output: `Blazor\tools\sfxstub\bin\Release\net472\SerialMonitor.exe`.

## Usage

1. Connect the board over USB.
2. Press **↻** next to the port box to refresh COM ports.
3. Select the port and baud rate (type it or pick from the `▾` list) and press **Connect**.
4. Data appears on the plot automatically. The input line at the bottom of the console sends text to the port (Enter or Send).

Data format: one line per sample, numbers separated by commas with a dot decimal separator.
The first non-numeric comma-separated line is treated as channel names (`X,Y,Z`).

### Modes

| Mode | Description |
|---|---|
| **Time** | Channel values over time, or XY plot when a channel is selected as the X axis |
| **Polar** | First two visible channels as a vector: R and φ; trail length is configurable |
| **3D** | First three visible channels as a 3D trajectory; drag to rotate; optional time axis and auto-spin |
| **FFT** | Spectrum of the first visible channel (up to 4096 points): sample rate, **frequency range from–to** (Hz, 0…Nyquist), **Log (dB)** (Y scale: dB / linear magnitude), **Log freq** (X scale: logarithmic / linear), window function, and the **Notes** switch (musical note scale C, C#, D… with octave under the frequency axis; the note nearest to the peak is highlighted in the channel color). The mouse cursor shows a ruler (frequency, \|X\|, note), click places markers A/B with Δf in Hz, drag zooms to a region, wheel/Ctrl/Shift/Alt zoom and pan; double click or `0` resets the view |

### Controls

- Left click — marker A / B; left drag — zoom region; middle button — pan; double click — reset view and markers.
- Wheel: `Ctrl` zoom to cursor, `Alt` stretch X, `Alt+Shift` stretch Y, `Shift` pan X, wheel pan Y.
- Keyboard: arrows pan, `+`/`-` zoom, `0` reset, Space pause, `F1` help, `F12` cycle theme, `Esc` close dialogs/menus.
- Right click on the plot — export SVG / PNG snapshot or CSV data (optionally limited to an X range and a Y range).

### Channels panel

Switches toggle visibility, color swatches edit colors, **…** opens channel settings (name, color, width, line
style, smoothing and window). The **X axis** selector switches the time mode into an XY plot. The **×** button
(or the Channels toolbar button) hides the panel.

### Console and simulator

The console shows raw incoming/outgoing lines with timestamps; drag its splitter to resize. The simulator creates
virtual channels (sine, square, saw, noise, constant, random walk) with frequency, amplitude and offset, and can run
alongside a real port.

### Tools menu

Plot ranges, reset view/markers, full reset, global smoothing, DTR on connect, port encoding (UTF-8, Windows-1251,
ASCII, UTF-16), language (Russian/English), theme.

## Themes

Five themes following the `Skills` theme system (TAGviewer): **light** (no class), **dark**, **cyberpunk**
(default), **Windows XP** and **anime**. Switch with `F12` (light → dark → cyberpunk →
Windows XP → anime) or Tools → Theme. The theme is stored in `settings.json` and `localStorage`, applied before the
first paint (no flash) and synced between windows via the `storage` event. Components use semantic CSS tokens only,
so inputs, selects, menus, toggles and scrollbars match every theme. New channels get the palette of the active theme.

## Demo mode for visual checks

```powershell
$env:SERIALMONITOR_DEMO="Time"        # Time / Polar / ThreeD / Fft
$env:SERIALMONITOR_THEME="cyberpunk"  # light / dark / cyberpunk / winxp / anime
$env:SERIALMONITOR_CONSOLE="150"      # console height in px
.\Blazor\publish\SerialMonitor.exe
```

Extra variables: `SERIALMONITOR_TOOLS=1`, `SERIALMONITOR_3D_TIME=0..3`, `SERIALMONITOR_DEMO_CHANNELS=1..3`,
`SERIALMONITOR_MARKER_A`, `SERIALMONITOR_MARKER_B`.

## Project layout

```
Blazor/
  SerialMonitor.Blazor.csproj — MAUI Blazor Hybrid project (net10.0-windows, System.IO.Ports)
  Pages/Home.razor            — the whole UI: toolbar, plot, channels, console, dialogs
  Services/AppState.cs        — app state, serial port, simulator, settings persistence
  Services/ExportService.cs   — SVG/PNG/CSV save dialogs
  Core/Theme.cs               — 5 themes: names, channel palettes, plot colors
  Core/SvgPlotter.cs          — SVG rendering (time/XY, polar, 3D, FFT), adaptive viewBox
  Core/DataHub.cs, Channel.cs, Simulator.cs, SerialLink.cs, Fft.cs, PlotMath.cs, PlotSettings.cs, Settings.cs, Lang.cs
  wwwroot/index.html          — anti-flash theme init, loading screen
  wwwroot/css/app.css         — tokens for all five themes and every component
  wwwroot/js/app.js           — theme, wheel zoom, ResizeObserver for the plot, hotkeys, menu handling
  tools/sfxstub/              — separate SFX launcher (net472), excluded from the MAUI project build
  screenshots/                — visual check screenshots
```

Settings are saved to `%AppData%\SerialMonitor\settings.json`.

> **Rename (v2.2.0):** the app is now called **Serial monitor** (matching the repository): exe `SerialMonitor.exe`, SFX extraction to `%LOCALAPPDATA%\SerialMonitor\App`, settings in `%AppData%\SerialMonitor\settings.json`. Legacy `%AppData%\SerialPlotter\settings.json` and `SERIALPLOTTER_*` demo environment variables are still accepted as a fallback.
