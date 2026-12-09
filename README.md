# Laptop Keyboard Locker

**English** | [Tiếng Việt](README.vi.md)

A lightweight Windows 11 system tray utility to **temporarily disable your laptop's built-in keyboard on the fly without rebooting**, while keeping external USB/Bluetooth keyboards, touchpads, mice, and other peripherals fully active.

---

## The Problem

On most Windows laptops (such as Dell, HP, Lenovo, etc.), the built-in keyboard connects via an internal PS/2 controller (`ACPI\...` / `i8042prt`). Because Windows treats PS/2 as a legacy non-PnP device:

- **Device Manager** often grays out *Disable device* for the built-in keyboard.
- Disabling it via `pnputil`, `devcon`, or modifying `i8042prt` in the registry **forces a full Windows restart** every time you want to turn it off—and another restart to turn it back on.

**Laptop Keyboard Locker** solves this by using the **Interception** kernel filter driver to intercept and drop keystrokes **only** from the internal `ACPI\...` keyboard in real time. Once the driver is installed (a one-time setup), you can toggle your laptop keyboard **ON or OFF instantly with zero reboots**.

---

## Common Use Cases

1. **Limited Desk Space *(Primary Use Case)*:** Place a mechanical or external keyboard directly on top of your laptop's built-in keyboard to save desk space without triggering accidental keypresses underneath.

   ![Limited Desk Space](photos/Limited%20Desk%20Space.png)

2. **Preventing Accidental Keypresses by Children:** Lock the built-in keyboard while kids watch YouTube or cartoons so they cannot accidentally exit videos, close tabs, or trigger unintended shortcuts.

   ![Prevent Accidental Keystrokes](photos/Prevent%20Accidental%20Keystrokes.png)

3. **Cleaning the Laptop Keyboard:** Temporarily lock the keyboard while wiping down dust or cleaning keys to avoid typing random characters or triggering unwanted actions.

   ![Keyboard Cleaning](photos/Keyboard%20Cleaning.png)

---

## Why This Project?

- **Built-in keyboard only (unlike general lockers):** Tools like `iwck` or `Keyboard Lock` use global hooks that block *all* keyboards—including your external USB keyboard. This project filters only the internal `ACPI\...` device so you can keep typing on external keyboards and using your touchpad.
- **Transparent single-file source (no sketchy `.exe` downloads):** The entire application lives in one readable C# file (`LaptopKeyboardLocker.cs`) with no network calls or logging. You can inspect the code and compile a clean executable yourself using Windows 11's built-in `csc.exe` via `build.bat`, avoiding unverified `.exe` binaries from random websites. *(The required kernel filter driver is fetched directly from the official `oblitum/Interception` GitHub release.)*
- **Easy to customize:** Want a different hotkey, an auto-unlock timer, or extra device filtering? Edit a few lines in `LaptopKeyboardLocker.cs` and run `build.bat`—no Visual Studio or external SDK needed.

---

## Features

- **Targets only the built-in keyboard:** Automatically detects `ACPI\...` internal keyboards and leaves external USB keyboards, Bluetooth keyboards, touchpads, and mice untouched.
- **Instant toggle without rebooting:**
  - Press **`Ctrl + Alt + F12`** (works from your external keyboard), **or**
  - **Double-click** the System Tray icon (or right-click → *Khóa / Mở lại bàn phím laptop*).
- **Visual status indicator:** Green tray icon = laptop keyboard active; Red crossed-out icon = laptop keyboard locked.
- **Built-in failsafe:** Exiting the app immediately restores the built-in keyboard.
- **Auto-lock CLI flag:** Launch `LaptopKeyboardLocker.exe --lock` to start with the laptop keyboard locked immediately.
- **Device inspector:** Right-click the tray icon → *Xem bàn phím đã phát hiện...* to verify which keyboard slots are marked internal vs. external.

---

## Project Structure

| File | Purpose |
| :--- | :--- |
| `LaptopKeyboardLocker.cs` | C# source code for the System Tray utility |
| `LaptopKeyboardLocker.exe` | Pre-built 64-bit Windows executable (with embedded `app.ico`) |
| `app.ico` | Multi-resolution application icon |
| `build.bat` | Compiles `LaptopKeyboardLocker.cs` using the built-in .NET Framework 4 `csc.exe` |
| `1-Cai-Dat-Driver.bat` | Elevated launcher to download & install the Interception driver (`v1.0.1`) |
| `2-Go-Driver.bat` | Elevated launcher to cleanly uninstall the Interception driver |
| `setup-interception.ps1` | PowerShell helper that downloads `Interception.zip` and copies `interception.dll` (x64) |

---

## Getting Started

### 1. One-Time Driver Setup
1. Double-click **`1-Cai-Dat-Driver.bat`** and accept the Administrator (UAC) prompt.
2. **Restart Windows once** so the Interception filter driver loads.

### 2. Daily Usage (No Reboots Needed)
1. Run **`LaptopKeyboardLocker.exe`** (optionally with `--lock`).
2. Toggle the built-in keyboard anytime via **`Ctrl + Alt + F12`** or by **double-clicking the tray icon**.

### 3. Building from Source (Optional)
No Visual Studio or external SDK is required—Windows 11 includes the C# compiler:
```bat
build.bat
```
*(Close `LaptopKeyboardLocker.exe` from the tray before rebuilding.)*

### 4. Uninstalling the Driver
If you no longer need the tool, run **`2-Go-Driver.bat`** as Administrator and restart Windows once to remove the filter driver.

---

## Notes & Limitations

- **Hardware / Fn Hotkeys (e.g., Dell `F11`/`F12` Brightness):** Some laptop `Fn` actions (such as screen brightness or keyboard backlight) are handled directly by the Embedded Controller (EC) / ACPI rather than the PS/2 keyboard driver. On Dell laptops, pressing **`Fn + Esc`** enables **Fn Lock**, which routes `F1–F12` through the standard keyboard driver so they are blocked as well.
- **Power Button:** The physical power button is wired independently and is not affected.
- **Windows Security & Anti-Cheat Compatibility:**
  - The Interception driver (`v1.0.1`) may be blocked if **Memory Integrity (Core Isolation / HVCI)** is enabled in Windows Security, and some kernel-level game anti-cheats (e.g., Riot Vanguard, FACEIT AC) forbid it.
  - Because Interception operates as a kernel-level input filter while installed, uninstall it with `2-Go-Driver.bat` if you no longer use this utility.
