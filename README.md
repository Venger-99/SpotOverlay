<p align="center">
  <img src="SpotOverlay.png" width="160" alt="SpotOverlay logo">
</p>

<h1 align="center">SpotOverlay</h1>

<p align="center">
  Lightweight Spotify desktop overlay for Windows 11
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Windows-11-0078D4?style=flat-square&logo=windows">
  <img src="https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet">
  <img src="https://img.shields.io/badge/Spotify-1DB954?style=flat-square&logo=spotify&logoColor=white">
  <img src="https://img.shields.io/badge/Version-1.0.0-success?style=flat-square">
  <img src="https://img.shields.io/badge/Architecture-x64-blue?style=flat-square">
</p>

<p align="center">
  <a href="https://github.com/Venger-99/SpotOverlay/releases/latest/download/SpotOverlay-Setup.exe">
    <strong>Download SpotOverlay</strong>
  </a>
  |
  <a href="https://github.com/Venger-99/SpotOverlay/releases">
    Releases
  </a>
</p>

---

## About

SpotOverlay is a minimal, always-on-top desktop overlay
for controlling Spotify without switching applications.

The overlay remains almost invisible during normal use
and becomes fully visible when the Ctrl key is held.

It uses the native Windows Media Session API and does not
require Spotify API credentials, access tokens, browser
extensions or external servers.

## Features

- Minimal interface with three playback buttons.
- 10% opacity in idle mode.
- 100% opacity while holding Ctrl.
- Click-through mode when Ctrl is released.
- Previous track, play/pause and next track.
- Drag-and-drop positioning.
- Persistent position settings.
- Optional Windows autostart.
- No taskbar clutter.
- Native Windows media integration.
- Standalone Windows installer.
- No administrator privileges required.

## Controls

| Shortcut | Action |
|---|---|
| Ctrl | Activate overlay |
| Ctrl + Left Click (left) | Previous track |
| Ctrl + Left Click (center) | Play / Pause |
| Ctrl + Left Click (right) | Next track |
| Ctrl + Right Click + Drag | Move overlay |
| Release Ctrl | Return to click-through mode |

## Installation

1. Download `SpotOverlay-Setup.exe` from Releases.
2. Run the installer.
3. Choose desktop shortcut and autostart options.
4. Launch Spotify and start playback.
5. Hold Ctrl to interact with the overlay.

The installer includes the .NET runtime.
A separate .NET installation is not required.

## Requirements

- Windows 11 x64.
- Spotify desktop application.
- An active Spotify media session.

Spotify itself requires an internet connection
for online music playback.

## Technology

| Component | Technology |
|---|---|
| Language | C# |
| UI framework | WPF |
| Runtime | .NET 9 |
| Media control | Windows GSMTC API |
| Native integration | Win32 API |
| Configuration | JSON |
| Installer | Inno Setup |

## Project structure

```text
SpotOverlay/
├── App.xaml
├── App.xaml.cs
├── AssemblyInfo.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── NativeMethods.cs
├── Settings.cs
├── SpotifyController.cs
├── SpotOverlay.csproj
├── SpotOverlay.ico
├── SpotOverlay.png
├── SpotOverlay.iss
├── .gitignore
└── README.md
```

## Build from source

Install the .NET 9 SDK, then run:

```powershell
git clone https://github.com/Venger-99/SpotOverlay.git
cd SpotOverlay
dotnet build -c Release
dotnet run
```

### Build standalone executable

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

### Build installer

Install Inno Setup and compile `SpotOverlay.iss`
after publishing the standalone executable.

The installer is generated in:

```text
Installer/SpotOverlay-Setup.exe
```

## Configuration

Application files and settings are stored in:

```text
%LOCALAPPDATA%\SpotOverlay\
```

Example settings:

```json
{
  "Left": null,
  "Top": null,
  "IdleOpacity": 0.10,
  "ActiveOpacity": 1.00,
  "AutoStart": true
}
```

## Limitations

- Exclusive fullscreen games may hide the overlay.
- Spotify must expose an active Windows media session.
- The installer is not digitally signed.
- Windows SmartScreen may display a warning.
- Reinstalling with the current installer resets position settings.

## Privacy

SpotOverlay communicates with local Windows media sessions.
Its application code does not require Spotify credentials
or implement telemetry collection.

---

# Русский

## Описание

SpotOverlay — минималистичный оверлей для управления
Spotify поверх остальных окон Windows 11.

Приложение позволяет переключать музыку, не сворачивая
игры и рабочие программы.

В обычном состоянии непрозрачность составляет 10%.
При зажатии Ctrl кнопки становятся полностью видимыми
и доступными для взаимодействия.

## Возможности

- Управление Spotify поверх других окон.
- Предыдущий и следующий трек.
- Пауза и воспроизведение.
- Сквозные клики в неактивном состоянии.
- Перемещение оверлея по экрану.
- Сохранение расположения.
- Автозагрузка Windows.
- Отсутствие отдельного окна на панели задач.
- Автономный установщик.
- Работа без Spotify API и токенов.

## Управление

| Комбинация | Действие |
|---|---|
| Ctrl | Активация оверлея |
| Ctrl + ЛКМ слева | Предыдущий трек |
| Ctrl + ЛКМ по центру | Пауза / воспроизведение |
| Ctrl + ЛКМ справа | Следующий трек |
| Ctrl + ПКМ + мышь | Перемещение |
| Отпустить Ctrl | Возврат к 10% непрозрачности |

## Скачать

[Скачать SpotOverlay-Setup.exe](https://github.com/Venger-99/SpotOverlay/releases/latest/download/SpotOverlay-Setup.exe)

## Разработчик

TudjixLab

## Disclaimer

SpotOverlay is an independent application.
It is not affiliated with or endorsed by Spotify.
Spotify is a trademark of its respective owner.

---

<p align="center">
  Developed by <strong>TudjixLab</strong>
</p>
