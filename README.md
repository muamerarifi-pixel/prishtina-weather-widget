# PrishtinaWeather Widget (Windows 10 / 11)

Lightweight native Windows System Tray widget with live Prishtina weather, official BIK Kosovo prayer times, and laptop cooling/RAM controls.

## Features
- **Native Windows 11 System Tray icon** with dynamic 32×32 Fluent 3D weather icon (auto-pinned next to Wi-Fi/Volume/Battery — zero taskbar flicker).
- **Frosted Acrylic Blur flyout** matched to Windows 11 Quick Settings.
- **24-hour horizontally scrollable forecast** (touchpad swipe, mouse wheel, or click-and-drag) + **5-day forecast**.
- **Official BIK Kosovo prayer times** (all 8 daily times including *Imsaku*, bundled offline in `takvimi_ks.json` with live countdown to next prayer).
- **Live CPU temperature & 3 power/fan modes** (*I Qetë / Standard / Performancë* — direct EC fan control on ASUS laptops, power-mode fallback on all other Windows laptops).
- **1-click `Pastro RAM & Ftoh`** button (safe working-set trim, temp cleanup, and 25-second max fan cooling burst on ASUS).
- **No Admin required** — installs per-user into `%LocalAppData%\Programs\PrishtinaWeather`, auto-starts with Windows, and uninstalls cleanly from *Settings → Apps*.

## Installation
1. Download **`PrishtinaWeather-Setup.msi`** from the [Releases](https://github.com/muamerarifi-pixel/prishtina-weather-widget/releases/latest) page.
2. Double-click the `.msi` to install (no administrator rights required).
3. The weather icon appears automatically in your bottom-right System Tray and launches at every sign-in.

## Uninstall
Uninstall anytime from **Windows Settings → Apps → Installed apps → PrishtinaWeather**.
