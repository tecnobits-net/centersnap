# CenterSnap

**A lightweight, 100% portable Windows 10/11 utility to center and resize any application window with pixel-level precision.**

Built for content creators, streamers, and productivity-focused Windows users, **CenterSnap** delivers a clean Windows 11 Dark Mode interface in a single tiny executable (~65 KB) with zero external dependencies, no installer, and no administrator (UAC) privileges required.

### [⬇ Download Latest Release (Portable)](https://github.com/tecnobits-net/centersnap/releases/latest)

---

## Screenshots

| Main Window | Centered Confirmation |
| :---: | :---: |
| ![CenterSnap Main Interface](assets/screenshot-main.png) | ![CenterSnap Window Centered Confirmation](assets/screenshot-centered.png) |

---

## Key Features

- **Pixel-Exact DWM Centering:** Uses `DwmGetWindowAttribute` (`DWMWA_EXTENDED_FRAME_BOUNDS`) to compensate for invisible Windows 10/11 drop-shadow borders, centering windows accurately inside the monitor's `WorkingArea` without overlapping the taskbar.
- **Multi-Monitor & Per-Monitor DPI v2 Aware:** Detects the active monitor via `Screen.FromHandle` and scales cleanly across high-DPI and mixed-DPI setups.
- **Creator Resize Presets:** Quickly snap windows to `Keep Original`, `720p (1280×720)`, `900p (1600×900)`, or `80% Screen` (automatically clamped to smaller screens, while keeping fixed-size dialogs at their original size).
- **Real-Time Window Picker & Live Status:** Lists open visible windows with their real application icons and live dimensions (`Current size: W × H px • Monitor N (Primary/Secondary)`). Automatically restores minimized or maximized windows (`SW_RESTORE`) before centering.
- **Global Hotkey (`Ctrl + Alt + C`):** Instantly center the foreground window from anywhere using the official Win32 `RegisterHotKey` API (no low-level keyboard hooks).
- **System Tray & Windows Startup Support:** Optional minimize-to-tray on close with a dark context menu, and optional startup launch (`--tray`) via `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`.
- **100% Portable Persistence:** Stores preferences in a local `settings.ini` file right next to `CenterSnap.exe`.

---

## System Requirements

- **Operating System:** Windows 10 or Windows 11
- **Runtime:** .NET Framework 4.8 (pre-installed on Windows 10/11)
- **Installation:** None — single portable `.exe` (~65 KB), no UAC / admin rights required

---

## Usage

1. Download **`CenterSnap-v1.0.0-Portable.zip`** or **`CenterSnap.exe`** from the [Releases page](https://github.com/tecnobits-net/centersnap/releases/latest).
2. Extract (if using the `.zip`) and run `CenterSnap.exe`.
3. Select a window from the dropdown (or press **`Ctrl + Alt + C`** anywhere to center the active foreground window).
4. Optionally choose a resize preset (`720p`, `900p`, or `80% Screen`) and click **CENTER WINDOW**.

---

## Building from Source

Requires the .NET Framework 4.x C# compiler (`csc.exe`, included with Windows) or Visual Studio:

```bat
build.bat
```

Output will be compiled to `bin\Release\CenterSnap.exe`.

---

## Author & Support

- **Website:** [tecnobits.net](https://tecnobits.net/)
- **Support the project:** [Buy me a coffee on Ko-fi](https://ko-fi.com/tecnobits)
- **License:** [MIT License](LICENSE) — © 2026 Marco Velarde (tecnobits.net)
