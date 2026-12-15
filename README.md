# TempWidgetV4

*Read this in: **English** | [Türkçe](README.tr.md)*

An ultra-lightweight (**~3 MB**), portable, dark-themed **CPU / GPU / Disk / RAM desktop monitor** designed for Windows 10 & Windows 11.

> Ships as a **single ~3 MB `.exe`** built on `.NET Framework 4.8` (pre-installed on Windows 10/11) — **no installer, no external DLLs, and no `.NET` runtime download required.**

---

## Features

* **~3 MB Single-File Portable App:** Down from 182 MB in V3 to **3.00 MiB** via `.NET Framework 4.8` + `Costura.Fody`, with zero extra runtime downloads.
* **Dynamic Thermal Color Mode (Default) + 3 Aesthetic Themes:** Automatically shifts digits from **Green → Amber → Red** based on temperature/load, plus optional **critical red border alerts** and 3 clean static themes (*Orange & Green*, *Ice Blue & Orange*, *Blue & Purple*).
* **Architecture-Aware Thermal Profiles:** Automatically selects sensible warning/critical thresholds for your CPU & GPU architecture (AMD Ryzen AM5/X3D/AM4, Intel 6th–14th Gen / Core Ultra, Laptop `+5°C` tolerance, NVIDIA RTX/GTX, AMD Radeon, Intel Arc, NVMe/SATA SSD, HDD), with `Auto`, `Cool`, and `Hot / Laptop` presets.
* **Modular RAM & Disk Card (4-Way Docking + Single-Card 4-Row Mode):**
  * Keep the iconic `76×76` CPU/GPU square alone,
  * Dock the **RAM % & Hottest Disk °C** module **Below, Above, Right, or Left** in either **Compact Card (`76×46`)** or **Twin Square (`76×76`)** style,
  * Or switch to **Single Card 4-Row (`76×88`)** showing `CPU / GPU / DSK / RAM` in one aligned compact card.
* **Sleep-Safe HDD Polling:** Uses Windows `GetDevicePowerState` to inspect drive power state without spinning up sleeping mechanical HDDs, plus an optional **SSD / NVMe only** filter.
* **Smooth 4-Corner Scaling (`1.0× – 2.0×`):** Drag any of the 4 corners (with the opposite corner anchored in place) to resize smoothly with crisp WPF vector rendering; double-click any corner to reset to `1.0×`.
* **Custom Dark Dialogs & Tooltip:** Bespoke `#12151C` + `Nunito` dark windows for PawnIO setup, sensor/profile diagnostics (with clipboard copy), and a rounded 2-column hover tooltip showing per-drive temperatures and exact physical RAM (`GlobalMemoryStatusEx`).
* **Unified Compact Dark Menu & Bilingual UI (`EN / TR`):** Identical 11-row dark slate menu from both the widget and system tray, with automatic system language detection and instant `Auto / English / Türkçe` switching.
* **Auto & Manual Game Lock (Click-Through) + UAC-Free Startup:** Automatically engages temporary click-through lock whenever a fullscreen / borderless fullscreen game is in the foreground (ignoring normal maximized apps and desktop) and releases it on Alt+Tab or exit; double-click the tray icon to toggle manual lock. Native Task Scheduler COM API (`Schedule.Service`) starts elevated at logon without UAC prompts.

---

## Download & Usage

1. Download **`TempWidgetV4.exe`** (~3 MB) from the **[Releases](../../releases)** page.
2. Place it in any folder and double-click to run.
   * *Because this is an unsigned indie tool, Windows SmartScreen or UAC may appear on manual launch — approve once. Enabling **Start with Windows** launches silently at logon without UAC.*
3. On first launch, if the Microsoft-signed **PawnIO** driver is not installed, click **Install Automatically** (`winget`) in the dark setup dialog.

> **Fullscreen Games Note:** As a WPF overlay window, the widget displays over **Borderless Windowed** games and intentionally avoids DirectX/Vulkan hooking to remain anti-cheat friendly.

---

## Building from Source

Requirements: **.NET SDK** with **.NET Framework 4.8 Targeting Pack** (Windows x64)

```powershell
dotnet build .\TempWidgetV4\TempWidgetV4.csproj -c Release
```

`Costura.Fody` automatically bundles all managed dependencies into a single standalone `TempWidgetV4.exe` (~3 MB) inside `TempWidgetV4\bin\Release\net48\win-x64\`.

Detailed documentation (Turkish):
* [TempWidgetV4_Kapsamli_Proje_Dokumantasyonu.md](TempWidgetV4_Kapsamli_Proje_Dokumantasyonu.md)
* [TempWidgetV4_Kapsamli_Proje_Dokumantasyonu.pdf](TempWidgetV4_Kapsamli_Proje_Dokumantasyonu.pdf)

---

## Uninstall

1. Delete `TempWidgetV4.exe`.
2. Uncheck **Start with Windows** from the menu (or delete the `TempWidgetV4` task in Task Scheduler).
3. Delete `%AppData%\TempWidgetV4`.
4. *(Optional)* Remove PawnIO from an elevated terminal: `winget uninstall namazso.PawnIO`.

---

## Third-Party Credits & License

* Source code is licensed under the **MIT License** ([LICENSE](LICENSE)).
* Hardware sensor reading powered by [LibreHardwareMonitorLib](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor) (**MPL-2.0**) and [PawnIO](https://pawnio.eu).
* Single-file assembly embedding powered by [Costura.Fody](https://github.com/Fody/Costura) (**MIT**).
* UI typography uses [Nunito](https://fonts.google.com/specimen/Nunito) from Google Fonts (**SIL Open Font License**).
